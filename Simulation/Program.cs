using System;
using System.Collections.Generic;
using System.Linq;
using Entities;
using Market;
using Market.Phases;
using Strategies;
using Services;
using Interfaces;

/// <summary>
/// Program główny symulacji rynku ekonomicznego
/// Tworzy środowisko z kupującymi, sprzedającymi i bankiem centralnym
/// Symuluje 300 tur z obserwowaniem inflacji i zysków sprzedawców
/// </summary>

const int Turns = 300;
const int SellerCount = 100;
const int BuyerCount = 500;

// Inicjalizacja banku centralnego z początkową inflacją 5% i podatkami 10000 zł
var bank = new CentralBank(0.05m, 10000m);
var purchaseManager = new PurchaseManager();
var offerFactory = new OfferFactory();

// Definiowanie faz każdej tury w porządku wykonania
// Każda faza ma konkretne zadania w symulacji
var phases = new List<ITurnPhase>
{
    new InflationUpdatePhase(),              // Aktualizacja inflacji przez bank centralny
    new SellerPricingPhase(),               // Sprzedawcy dostosowują ceny na podstawie strategii
    new SalaryPaymentPhase(30, benefit500Turn: 150), // Co 30 tur kupujący otrzymują pensję
    new PriceUpdatePhase(),                 // Ceny produktów aktualizowane z inflacją
    new OfferPublicationPhase(offerFactory), // Sprzedawcy publikują nowe oferty
    new OfferTickPhase()                    // Kupujący reagują na dostępne oferty
};

var simulation = new MarketSimulation(bank, phases);

// Random seed dla powtarzalności eksperymentów
var rng = new Random(42);

// Generowanie różnorodnej liczby produktów dla każdego sprzedawcy
// Wykorzystuje rozkład potęgowy (5-100 produktów) - niektórzy sprzedawcy mają więcej ofert
var sellerProductCounts = new List<int>();
for (int s = 0; s < SellerCount; s++)
{
    double u = rng.NextDouble();
    int productCount = (int)(5 + Math.Pow(u, 2) * 95); // Rozkład potęgowy
    sellerProductCounts.Add(productCount);
}
// Tworzenie sprzedawców z losowymi marżami zysku (10-25%)
for (int s = 0; s < SellerCount; s++)
{
    // Każdy sprzedawca ma marżę zysku między 10% a 25%
    var seller = new Seller(0.1m + (decimal)rng.NextDouble() * 0.15m);
    // Strategia adaptacyjna: sprzedawcy dostosowują ceny na podstawie popytu
    seller.PricingStrategy = new SimpleAdaptivePricingStrategy(0.02m, 3, 0.00m, 0.5m);

    int productCount = sellerProductCounts[s];
    // Każdy sprzedawca tworzy przypisaną mu liczbę produktów
    // 20% luxury, 80% essential
    for (int p = 0; p < productCount; p++)
    {
        int globalIndex = productIndex++;
        // 20% luxury, 80% essential
        var type = (globalIndex % 5 == 0) ? ProductType.Luxury : ProductType.Essential;
        decimal baseCost = Math.Round((decimal)(5 + rng.NextDouble() * (type == ProductType.Luxury ? 1000 : 50)), 2);
        var product = new Product($"Product_{s}_{p}", type, baseCost);
        seller.Products.Add(product);

        // Zarejestruj mapowanie produktu do sprzedawcy
        purchaseManager.RegisterProductSeller(product, seller);

        // Stwórz początkową ofertę dla tego produktu
        int qty = rng.Next(1, 20);
        int duration = rng.Next(5, 60);
        var offer = seller.PublishOffer(product, qty, duration, offerFactory);
        // Oferty są przechowywane w seller.Offers przez PublishOffer
    }

    simulation.Sellers.Add(seller);
    bank.Subscribe(seller);
}

// Trzy strategie zakupowe dostępne dla kupujących
var strategies = new Func<IBuyingStrategy>[] {
    () => new ConservativeStrategy(),  // Oszczędni - kupują tylko niezbędne
    () => new AggressiveStrategy(),    // Agresywni - kupują pomimo inflacji
    () => new LuxuryStrategy()         // Zainteresowani luksusem
};

// Tworzenie kupujących z różnorodnymi budżetami i strategiami
for (int b = 0; b < BuyerCount; b++)
{
    // Budżety od 200 zł do 20,200 zł - symuluje zmienność dochodów
    decimal budget = Math.Round((decimal)(200 + rng.NextDouble() * 20000), 2);
    decimal budget = Math.Round((decimal)(200 + rng.NextDouble() * 20000), 2); // 200 zł - 20 200 zł
    var stratFactory = strategies[rng.Next(strategies.Length)];
    var buyer = new Buyer(budget, stratFactory(), purchaseManager);

    // Potrzeby: 70% szans na potrzeby podstawowe, 30% na luksus
    if (rng.NextDouble() < 0.7) buyer.Needs.Add(ProductType.Essential);
    if (rng.NextDouble() < 0.3) buyer.Needs.Add(ProductType.Luxury);

    // Roczne dochody proporcjonalne do budżetu - simutuje realny wzór dochodów
    buyer.MonthlyIncome = Math.Round(budget * (decimal)(0.6 + rng.NextDouble() * 1.4), 2);

    simulation.Buyers.Add(buyer);
    bank.Subscribe(buyer);  // Kupujący obserwuje zmiany inflacji
}

// Czyszczenie dziennika transakcji przed symulacją
Services.TransactionLog.Clear();

var inflationHistory = new List<(int Turn, decimal Inflation)>();
var profitHistory = new List<(int Turn, decimal TotalProfit)>();
var transactionHistory = new List<(int Turn, int TxCount)>();

Console.WriteLine($"Starting simulation: {Turns} turns, {SellerCount} sellers, {BuyerCount} buyers.");
Console.WriteLine($"500+ benefit will be introduced at turn 150 (middle).\n");

// Run simulation with per-turn logging
for (int turn = 1; turn <= Turns; turn++)
{
    int txCountBefore = Services.TransactionLog.All().Count;
    
    simulation.NextTurn();
    
    int txCountAfter = Services.TransactionLog.All().Count;
    int txThisTurn = txCountAfter - txCountBefore;
    
    decimal totalProfit = 0m;
    foreach (var s in simulation.Sellers) totalProfit += s.Profit;
    
    inflationHistory.Add((turn, bank.Inflation));
    profitHistory.Add((turn, totalProfit));
    transactionHistory.Add((turn, txThisTurn));

    // Log every 30 turns + key moments (pandemic: 50,70,80; 500+ at 150/151)
    if (turn % 30 == 0 || turn == 1 || turn == 50 || turn == 70 || turn == 80 || turn == 150 || turn == 151 || turn == Turns)
    {
        Console.WriteLine($"Turn {turn}/{Turns}: Inflation={bank.Inflation:P2}, TxThisTurn={txThisTurn}, CumulativeProfit={totalProfit:0.00} zł");
    }
}

Console.WriteLine("\nSimulation completed.\n");

// Podsumowanie historii inflacji
Console.WriteLine("Historia inflacji (próbki m.in. pandemia 50,70,80):");
foreach (var (turn, inf) in inflationHistory.Where(x => x.Turn % 30 == 0 || x.Turn == 1 || x.Turn == 50 || x.Turn == 70 || x.Turn == 80 || x.Turn == 150 || x.Turn == 151))
{
    Console.WriteLine($"  Turn {turn}: {inf:P2}");
}
Console.WriteLine();

// Jawne wartości inflacji dla wymaganych tur
var requestedInflationTurns = new[] { 50, 60, 70, 80 };
Console.WriteLine("Inflation at specific turns (50, 60, 70, 80):");
foreach (var t in requestedInflationTurns)
{
    var val = inflationHistory.FirstOrDefault(x => x.Turn == t).Inflation;
    Console.WriteLine($"  Turn {t}: {val:P2}");
}
Console.WriteLine();

// Próbki transakcji z różnych okresów czasowych
var allTx = Services.TransactionLog.All();
Console.WriteLine($"Total transactions recorded: {allTx.Count}");
Console.WriteLine();

// Pokaż próbki z kluczowych tur na osi czasu
var sampleTurns = new[] { 1, 30, 60, 70, 90, 150, 154, 180, 240, 300 };
foreach (var sampleTurn in sampleTurns)
{
    var turnTx = allTx
        .Where(tx => tx.Turn == sampleTurn)
        .GroupBy(tx => tx.Product.Name)
        .Select(g => g.First())
        .Take(5)
        .ToList();
    if (turnTx.Any())
    {
        Console.WriteLine($"Sample transactions from Turn {sampleTurn} (distinct products):");
        foreach (var tx in turnTx)
        {
            var prod = tx.Product;
            Console.WriteLine($"  {tx.Price:0.00} zł - {prod.Name} (cost {prod.ProductionCost:0.00} zł) markup {(tx.Price - prod.ProductionCost):0.00} zł");
        }
    }
}
Console.WriteLine();

// Pokaż progresję w czasie
Console.WriteLine("Progresja zysków:");
foreach (var (turn, profit) in profitHistory.Where(x => x.Turn % 30 == 0 || x.Turn == 1 || x.Turn == 150 || x.Turn == 154))
{
    Console.WriteLine($"  Turn {turn}: {profit:0.00} zł");
}
Console.WriteLine();

Console.WriteLine("Transaction count per turn (samples):");
foreach (var (turn, txCount) in transactionHistory.Where(x => x.Turn % 30 == 0 || x.Turn == 1 || x.Turn == 150 || x.Turn == 154))
{
    Console.WriteLine($"  Turn {turn}: {txCount} transactions");
}
Console.WriteLine();

// Rozkład zysków sprzedawców
var sellers = simulation.Sellers;
decimal totalProfitSum = 0m;
foreach (var s in sellers) totalProfitSum += s.Profit;
Console.WriteLine($"Final total seller profit: {totalProfitSum:0.00} zł");
Console.WriteLine("Top 10 sellers by profit:");
foreach (var s in sellers.OrderByDescending(s => s.Profit).Take(10))
{
    Console.WriteLine($"Profit: {s.Profit:0.00} zł, Products: {s.Products.Count}");
}
Console.WriteLine();
Console.WriteLine("Bottom 10 sellers by profit:");
foreach (var s in sellers.OrderBy(s => s.Profit).Take(10))
{
    Console.WriteLine($"Profit: {s.Profit:0.00} zł, Products: {s.Products.Count}");
}

Console.WriteLine("\nGenerating inflation history chart...");
var plt = new ScottPlot.Plot();

double[] turns = inflationHistory.Select(x => (double)x.Turn).ToArray();
double[] inflationPercents = inflationHistory.Select(x => (double)(x.Inflation * 100m)).ToArray();

var inflationLine = plt.Add.Scatter(turns, inflationPercents);
inflationLine.LegendText = "Inflacja";
inflationLine.Color = ScottPlot.Colors.Blue;
inflationLine.LineWidth = 2;

double avgInflation = inflationPercents.Average();
var avgLine = plt.Add.HorizontalLine(avgInflation);
avgLine.LegendText = $"Średnia ({avgInflation:F2}%)";
avgLine.Color = ScottPlot.Colors.Green;
avgLine.LineWidth = 2;
avgLine.LinePattern = ScottPlot.LinePattern.Dashed;

var pandemicStartLine = plt.Add.VerticalLine(50);
pandemicStartLine.LegendText = "Początek pandemii (tura 50)";
pandemicStartLine.Color = ScottPlot.Colors.Red;
pandemicStartLine.LineWidth = 2;
pandemicStartLine.LinePattern = ScottPlot.LinePattern.Dotted;

var pandemicEndLine = plt.Add.VerticalLine(80);
pandemicEndLine.LegendText = "Koniec pandemii (tura 80)";
pandemicEndLine.Color = ScottPlot.Colors.Orange;
pandemicEndLine.LineWidth = 2;
pandemicEndLine.LinePattern = ScottPlot.LinePattern.Dotted;

var benefit500Line = plt.Add.VerticalLine(150);
benefit500Line.LegendText = "Świadczenia socjalne 500+ (tura 150)";
benefit500Line.Color = ScottPlot.Colors.Purple;
benefit500Line.LineWidth = 2;
benefit500Line.LinePattern = ScottPlot.LinePattern.Dotted;

plt.Title("Historia inflacji w symulacji rynku");
plt.XLabel("Tura (1 tura = 1 dzień)");
plt.YLabel("Inflacja (%)");
plt.ShowLegend();

plt.SavePng("inflation_history.png", 1200, 800);
Console.WriteLine("Chart saved as: inflation_history.png");
