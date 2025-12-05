using System;
using System.Collections.Generic;
using System.Linq;
using Entities;
using Market;
using Market.Phases;
using Strategies;
using Services;
using Interfaces;

const int Turns = 300;
const int SellerCount = 100;
const int BuyerCount = 500;
const int TotalProducts = 5000;

var bank = new CentralBank(0.05m, 10000m);
var purchaseManager = new PurchaseManager();
var offerFactory = new OfferFactory();

var phases = new List<ITurnPhase>
{
    new InflationUpdatePhase(),
    new SellerPricingPhase(),
    new SalaryPaymentPhase(30, benefit500Turn: 150),
    new PriceUpdatePhase(),
    new OfferPublicationPhase(offerFactory),
    new OfferTickPhase()
};

var simulation = new MarketSimulation(bank, phases);

var rng = new Random(42);

var sellerProductCounts = new List<int>();
for (int s = 0; s < SellerCount; s++)
{
    double u = rng.NextDouble();
    int productCount = (int)(5 + Math.Pow(u, 2) * 95);
    sellerProductCounts.Add(productCount);
}

int productIndex = 0;
for (int s = 0; s < SellerCount; s++)
{
    var seller = new Seller(0.1m + (decimal)rng.NextDouble() * 0.15m);
    seller.PricingStrategy = new SimpleAdaptivePricingStrategy(0.02m, 3, 0.00m, 0.5m);

    int productCount = sellerProductCounts[s];
    for (int p = 0; p < productCount; p++)
    {
        int globalIndex = productIndex++;
        // 20% luxury, 80% essential
        var type = (globalIndex % 5 == 0) ? ProductType.Luxury : ProductType.Essential;
        decimal baseCost = Math.Round((decimal)(5 + rng.NextDouble() * (type == ProductType.Luxury ? 1000 : 50)), 2);
        var product = new Product($"Product_{s}_{p}", type, baseCost);
        seller.Products.Add(product);

        // Register mapping for purchases
        purchaseManager.RegisterProductSeller(product, seller);

        // Create an initial offer for this product
        int qty = rng.Next(1, 20);
        int duration = rng.Next(5, 60);
        var offer = seller.PublishOffer(product, qty, duration, offerFactory);
        // Offers are stored in seller.Offers by PublishOffer
    }

    simulation.Sellers.Add(seller);
    bank.Subscribe(seller);
}

// Create buyers
var strategies = new Func<IBuyingStrategy>[] {
    () => new ConservativeStrategy(),
    () => new AggressiveStrategy(),
    () => new LuxuryStrategy()
};

for (int b = 0; b < BuyerCount; b++)
{
    // Assign budget according to a distribution
    decimal budget = Math.Round((decimal)(200 + rng.NextDouble() * 20000), 2); // 200 zł - 20 200 zł
    var stratFactory = strategies[rng.Next(strategies.Length)];
    var buyer = new Buyer(budget, stratFactory(), purchaseManager);

    // Needs: probability 70% essential, 30% luxury
    if (rng.NextDouble() < 0.7) buyer.Needs.Add(ProductType.Essential);
    if (rng.NextDouble() < 0.3) buyer.Needs.Add(ProductType.Luxury);

    // Monthly income proportional to budget
    buyer.MonthlyIncome = Math.Round(budget * (decimal)(0.6 + rng.NextDouble() * 1.4), 2);

    simulation.Buyers.Add(buyer);
    bank.Subscribe(buyer);
}

// Clear any existing transaction log
Services.TransactionLog.Clear();

var inflationHistory = new List<(int Turn, decimal Inflation)>();
var profitHistory = new List<(int Turn, decimal TotalProfit)>();
var transactionHistory = new List<(int Turn, int TxCount)>();

Console.WriteLine($"Starting simulation: {Turns} turns, {SellerCount} sellers (varied sizes), {BuyerCount} buyers.");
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

// Inflation history summary
Console.WriteLine("Inflation History (samples incl. pandemic 50,70,80):");
foreach (var (turn, inf) in inflationHistory.Where(x => x.Turn % 30 == 0 || x.Turn == 1 || x.Turn == 50 || x.Turn == 70 || x.Turn == 80 || x.Turn == 150 || x.Turn == 151))
{
    Console.WriteLine($"  Turn {turn}: {inf:P2}");
}
Console.WriteLine();

// Explicit inflation values for requested turns
var requestedInflationTurns = new[] { 50, 60, 70, 80 };
Console.WriteLine("Inflation at specific turns (50, 60, 70, 80):");
foreach (var t in requestedInflationTurns)
{
    var val = inflationHistory.FirstOrDefault(x => x.Turn == t).Inflation;
    Console.WriteLine($"  Turn {t}: {val:P2}");
}
Console.WriteLine();

// Transaction samples from different time periods
var allTx = Services.TransactionLog.All();
Console.WriteLine($"Total transactions recorded: {allTx.Count}");
Console.WriteLine();

// Show samples from key turns across timeline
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

// Show progression over time
Console.WriteLine("Profit progression:");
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

// Seller profit distribution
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
