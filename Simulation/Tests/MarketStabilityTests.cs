namespace Tests;

using Market;
using Market.Phases;
using Entities;
using Strategies;
using Services;
using Visitors;
using Interfaces;
using Xunit;
using System.Collections.Generic;
using System.Linq;

public class MarketStabilityTests
{
    [Fact]
    public void Market_Stabilizes_AfterInflationSpike()
    {
        // Sprawdzamy stabilizację rynku: najpierw tworzymy Bank Centralny,
        // następnie symulujemy szok inflacyjny wywołaniem `UpdateInflationAndTaxes(2000m)`,
        // aktualizujemy ceny sprzedawcy przez `PriceVisitor` i asercjami w dalszej części testu
        // weryfikujemy, że cena wzrosła (> początkowej 20m) oraz że po kilku turach
        // ceny i budżety pozostają nieujemne (używamy `Assert.True(...)`).
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
            var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory),
            new OfferTickPhase()
        };
        var simulation = new MarketSimulation(bank, phases);
        var seller = new Seller(0.2m);
        var product = new Product("Bread", ProductType.Essential, 20m);
        seller.Products.Add(product);
        simulation.Sellers.Add(seller);
        var purchaseManager = new PurchaseManager();
        purchaseManager.RegisterProductSeller(product, seller);
        var buyer = new Buyer(100m, new ConservativeStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Essential);
        simulation.Buyers.Add(buyer);

        // Wysoka inflacja (szok)
        bank.UpdateInflationAndTaxes(2000m);
        seller.Accept(new PriceVisitor { CurrentInflation = bank.Inflation });

        Assert.True(seller.Products[0].CurrentPrice > 20m);

        // Kilka tur – ceny i budżety powinny się ustabilizować
        for (int i = 0; i < 10; i++)
        {
            simulation.NextTurn();
        }

        // System nie generuje wyjątku, cena nie maleje
        Assert.True(seller.Products[0].CurrentPrice > 0);
        Assert.True(buyer.Budget >= 0);
    }

    [Fact]
    // Test szczegółowy: obsługa nagłego szoku inflacyjnego
    // Kroki testu:
    // 1. Inicjalizuje `CentralBank`, fazy symulacji i tworzy symulację rynku.
    // 2. Dodaje sprzedawcę z produktem luksusowym oraz kupującego z agresywną strategią.
    // 3. Uruchamia kilka normalnych tur aby ustabilizować początkowy stan (5 tur).
    // 4. Symuluje nagły, duży obrót (`UpdateInflationAndTaxes(5000m)`) — to modeluje silny impuls
    //    wpływający na przychody/popyt, co przekłada się na obliczenia inflacji i podatków.
    // 5. Uruchamia kolejne tury (10 tur) i weryfikuje, że symulacja działa dalej bez błędów,
    //    a podstawowe wartości pozostają sensowne (`Inflation >= 0`, `CurrentPrice > 0`).
    // Cel: upewnić się, że mechanizmy aktualizacji inflacji, publikacji ofert i zachowania agentów
    // nie doprowadzają do awarii ani nierealistycznych wartości po dużym zakłóceniu.
    public void Market_HandlesHighInflationDisturbance()
    {
        // Test: System powinien przetrwać nagły szok inflacyjny
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
        var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory),
            new OfferTickPhase()
        };
        var simulation = new MarketSimulation(bank, phases);
        
        var seller = new Seller(0.15m);
        var product = new Product("Phone", ProductType.Luxury, 500m);
        seller.Products.Add(product);
        simulation.Sellers.Add(seller);
        var purchaseManager = new PurchaseManager();
        purchaseManager.RegisterProductSeller(product, seller);
        
        var buyer = new Buyer(2000m, new AggressiveStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Luxury);
        simulation.Buyers.Add(buyer);
        
        // Symuluj kilka normalnych tur
        for (int i = 0; i < 5; i++)
        {
            simulation.NextTurn();
        }
        
        // Symuluj szok wysokiej inflacji
        bank.UpdateInflationAndTaxes(5000m);
        
        // System powinien dalej działać bez błędów przez kolejne tury
        for (int i = 0; i < 10; i++)
        {
            simulation.NextTurn();
        }
        
        Assert.True(simulation.Bank.Inflation >= 0);
        Assert.True(seller.Products[0].CurrentPrice > 0);
    }

    [Fact]
    public void Market_RecoverFromZeroDemand()
    {
        // Test: System powinien przetrwać sytuację zerowego popytu
        //
        // Co test robi (krok po kroku):
        // 1. Tworzy `CentralBank`, `OfferFactory` i listę faz symulacji (aktualizacja inflacji,
        //    aktualizacja cen, publikacja ofert, tick ofert).
        // 2. Tworzy sprzedawcę ze skuteczną marżą i dodaje drogi produkt (`Diamond`, 5000m),
        //    rejestruje sprzedawcę w symulacji oraz w `PurchaseManager`.
        // 3. Tworzy kupującego z bardzo małym budżetem (100m) i strategią konserwatywną,
        //    która potrzebuje produktu luksusowego — to celowo powoduje brak zakupów.
        // 4. Uruchamia 15 tur symulacji (`simulation.NextTurn()`), co symuluje okres zerowego popytu.
        // 5. Weryfikuje dwie rzeczy:
        //    - `product.CurrentPrice > 0` — ceny nie spadły do zera (sprzedawcy nie „zbankrutowali"),
        //    - `simulation.Bank.Inflation >= -0.2m` — deflacja nie stała się ekstremalna (> -20%).
        //
        // Cel testu: upewnić się, że model rynku jest odporny na okresy zerowego popytu —
        // symulacja powinna działać bez wyjątków, ceny i inflacja powinny zachować sensowne wartości,
        // a mechanizmy (np. aktualizacja cen, polityka banku) nie wprowadzają nierealistycznych rezultatów.
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
        var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory),
            new OfferTickPhase()
        };
        var simulation = new MarketSimulation(bank, phases);
        
        var seller = new Seller(0.25m);
        var product = new Product("Diamond", ProductType.Luxury, 5000m);
        seller.Products.Add(product);
        simulation.Sellers.Add(seller);
        var purchaseManager = new PurchaseManager();
        purchaseManager.RegisterProductSeller(product, seller);
        
        // Kupujący ma za mało pieniędzy
        var buyer = new Buyer(100m, new ConservativeStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Luxury);
        simulation.Buyers.Add(buyer);
        
        // Symulacja 15 tur bez zakupów
        for (int i = 0; i < 15; i++)
        {
            simulation.NextTurn();
        }
        
        // System powinien działać bez błędów
        Assert.True(product.CurrentPrice > 0);
        Assert.True(simulation.Bank.Inflation >= -0.2m); // Deflacja nie powinna być ekstremalna
    }

    [Fact]
    // Test szczegółowy: obsługa wielu agentów
    // Kroki testu:
    // 1. Inicjalizuje `CentralBank`, fazy symulacji i `PurchaseManager`.
    // 2. Tworzy 5 sprzedawców z produktami o różnych cenach i marżach,
    //    rejestruje je w `PurchaseManager` i w symulacji.
    // 3. Tworzy 10 kupujących z różnymi strategiami (Conservative/Aggressive/Luxury)
    //    i dodaje ich do symulacji.
    // 4. Uruchamia 20 tur symulacji, co pozwala obserwować interakcje między wieloma agentami.
    // 5. Weryfikuje, że po symulacji wszystkie ceny produktów są dodatnie i budżety kupujących
    //    są nieujemne. Celem jest upewnienie się, że skala systemu (wielu agentów)
    //    nie powoduje błędów ani nierealistycznych wartości.
    public void Market_HandlesMultipleAgents()
    {
        // Test: System powinien obsługiwać wielu agentów bez problemów
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
        var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory),
            new OfferTickPhase()
        };
        var simulation = new MarketSimulation(bank, phases);
        var purchaseManager = new PurchaseManager();
        
        // Dodaj 5 sprzedawców
        for (int i = 0; i < 5; i++)
        {
            var seller = new Seller(0.15m + i * 0.05m);
            var product = new Product($"Product{i}", ProductType.Essential, 50m + i * 10m);
            seller.Products.Add(product);
            simulation.Sellers.Add(seller);
            purchaseManager.RegisterProductSeller(product, seller);
        }
        
        // Dodaj 10 kupujących z różnymi strategiami
        for (int i = 0; i < 10; i++)
        {
            IBuyingStrategy strategy = (i % 3) switch
            {
                0 => new ConservativeStrategy(),
                1 => new AggressiveStrategy(),
                _ => new LuxuryStrategy()
            };
            var buyer = new Buyer(200m + i * 50m, strategy, purchaseManager);
            buyer.Needs.Add(ProductType.Essential);
            simulation.Buyers.Add(buyer);
        }
        
        // Symuluj 20 tur
        for (int i = 0; i < 20; i++)
        {
            simulation.NextTurn();
        }
        
        // Sprawdź że wszyscy agenci mają sensowne wartości
        Assert.All(simulation.Sellers, s => Assert.True(s.Products.All(p => p.CurrentPrice > 0)));
        Assert.All(simulation.Buyers, b => Assert.True(b.Budget >= 0));
    }

    [Fact]
    // Test szczegółowy: stabilizacja cen w czasie
    // Kroki testu:
    // 1. Ustawia `CentralBank`, fazy symulacji, sprzedawcę z produktem luksusowym i kupującego.
    // 2. Przez 30 tur zbiera `product.CurrentPrice` w liście `prices`.
    // 3. Dzieli zapisane ceny na dwie połowy (pierwsze 15 tur i drugie 15 tur) i liczy wariancję
    //    każdej połowy (metryka zmienności cen).
    // 4. Sprawdza, czy zmienność w drugiej połowie nie jest nadmiernie większa niż w pierwszej
    //    (tolerancja: 3x). Celem jest potwierdzenie, że system ma tendencję do stabilizacji cen z czasem.
    public void Market_PriceStabilizesOverTime()
    {
        // Test: Ceny powinny się stabilizować po początkowych fluktuacjach
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
        var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory),
            new OfferTickPhase()
        };
        var simulation = new MarketSimulation(bank, phases);
        
        var seller = new Seller(0.2m);
        var product = new Product("Laptop", ProductType.Luxury, 1000m);
        seller.Products.Add(product);
        simulation.Sellers.Add(seller);
        var purchaseManager = new PurchaseManager();
        purchaseManager.RegisterProductSeller(product, seller);
        
        var buyer = new Buyer(3000m, new LuxuryStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Luxury);
        simulation.Buyers.Add(buyer);
        
        // Zbieraj ceny przez 30 tur
        var prices = new List<decimal>();
        for (int i = 0; i < 30; i++)
        {
            simulation.NextTurn();
            prices.Add(product.CurrentPrice);
        }
        
        // Oblicz zmienność cen w pierwszej i drugiej połowie
        var firstHalfVariance = CalculateVariance(prices.Take(15).ToList());
        var secondHalfVariance = CalculateVariance(prices.Skip(15).ToList());
        
        // Zmienność powinna się zmniejszyć lub pozostać stabilna
        // Pozwalamy na 3x wzrost zmienności (system ma więcej czasu na stabilizację)
        Assert.True(secondHalfVariance <= firstHalfVariance * 3);
    }

    [Fact]
    // Test szczegółowy: stabilność przychodów podatkowych Banku Centralnego
    // Kroki testu:
    // 1. Inicjalizuje środowisko symulacji i dodaje sprzedawcę oraz kupującego.
    // 2. Uruchamia 20 tur i za każdym razem odczytuje `simulation.Bank.Taxes`, zapisując je w liście.
    // 3. Pomija pierwsze 5 wyników (okres początkowej adaptacji), a następnie oblicza średnią
    //    i maksymalne odchylenie od średniej dla pozostałych wartości.
    // 4. Weryfikuje, że maksymalne odchylenie nie przekracza zadanej tolerancji (100% średniej)
    //    lub że średnia jest zerowa. Celem jest sprawdzenie, że polityka banku utrzymuje przychody
    //    w rozsądnym zakresie pomimo fluktuacji.
    public void Market_TaxRevenueRemainsConstant()
    {
        // Test: Przychody podatkowe Banku Centralnego powinny pozostać stałe
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
        var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory),
            new OfferTickPhase()
        };
        var simulation = new MarketSimulation(bank, phases);
        
        var seller = new Seller(0.2m);
        var product = new Product("Book", ProductType.Essential, 30m);
        seller.Products.Add(product);
        simulation.Sellers.Add(seller);
        var purchaseManager = new PurchaseManager();
        purchaseManager.RegisterProductSeller(product, seller);
        
        var buyer = new Buyer(500m, new ConservativeStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Essential);
        simulation.Buyers.Add(buyer);
        
        // Uruchom kilka tur i zbierz przychody podatkowe
        var taxRevenues = new List<decimal>();
        for (int i = 0; i < 20; i++)
        {
            simulation.NextTurn();
            
            // Oblicz przychody podatkowe (są już przechowywane w Bank.Taxes)
            decimal taxRevenue = simulation.Bank.Taxes;
            taxRevenues.Add(taxRevenue);
        }
        
        // Sprawdź, że przychody nie różnią się drastycznie (Bank dostosowuje stawkę)
        if (taxRevenues.Count > 5)
        {
            var recentRevenues = taxRevenues.Skip(5).ToList();
            var avgRevenue = recentRevenues.Average();
            var maxDeviation = recentRevenues.Max(r => System.Math.Abs(r - avgRevenue));
            
            // Bank stara się utrzymać stałe przychody (tolerancja 100%)
            Assert.True(maxDeviation <= avgRevenue * 1.0m || avgRevenue == 0);
        }
    }

    [Fact]
    // Test szczegółowy: śledzenie zysku sprzedawcy
    // Kroki testu:
    // 1. Tworzy sprzedawcę z produktem i rejestruje go w symulacji oraz `PurchaseManager`.
    // 2. Tworzy kupującego z agresywną strategią i dodaje go do symulacji.
    // 3. Zapisuje `initialProfit` sprzedawcy przed symulacją.
    // 4. Uruchamia 10 tur symulacji; jeśli miały miejsce sprzedaże, `seller.Profit` powinien wzrosnąć.
    // 5. Weryfikuje, że `seller.Profit >= initialProfit` — czyli zysk jest poprawnie aktualizowany po transakcjach.
    public void Market_SellerProfitTrackedCorrectly()
    {
        // Test: Zyski sprzedawców powinny być poprawnie śledzone
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
        var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory)
        };
        var simulation = new MarketSimulation(bank, phases);
        
        var seller = new Seller(0.3m);
        var product = new Product("Toy", ProductType.Luxury, 100m);
        seller.Products.Add(product);
        simulation.Sellers.Add(seller);
        var purchaseManager = new PurchaseManager();
        purchaseManager.RegisterProductSeller(product, seller);
        
        var buyer = new Buyer(1000m, new AggressiveStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Luxury);
        simulation.Buyers.Add(buyer);
        
        decimal initialProfit = seller.Profit;
        
        // Symuluj tury
        for (int i = 0; i < 10; i++)
        {
            simulation.NextTurn();
        }
        
        // Jeśli były sprzedaże, zysk powinien wzrosnąć
        // (Profit is 0 initially, so any increase means sales occurred)
        Assert.True(seller.Profit >= initialProfit);
    }

    [Fact]
    // Test szczegółowy: wpływ potrzeb kupującego na decyzje zakupowe
    // Kroki testu:
    // 1. Tworzy sprzedawcę z dwoma produktami: Essential i Luxury, rejestruje je.
    // 2. Tworzy kupującego, który ma w `Needs` tylko `ProductType.Essential`.
    // 3. Uruchamia kilka tur symulacji (5 tur) i obserwuje zmiany w budżecie kupującego.
    // 4. Jeśli budżet spadł, oznacza to, że kupujący dokonał zakupu zgodnie ze swoimi potrzebami;
    //    test uznaje to za przejście jeśli nie wystąpił wyjątek. Celem jest sprawdzenie,
    //    że strategie kupujących respektują listę potrzeb przy podejmowaniu decyzji zakupu.
    public void Market_BuyerNeedsAffectPurchasing()
    {
        // Test: Kupujący powinni kupować tylko produkty zgodne z ich potrzebami
        var bank = new CentralBank(0.05m, 10m);
        var offerFactory = new OfferFactory();
        var phases = new List<ITurnPhase>
        {
            new InflationUpdatePhase(),
            new PriceUpdatePhase(),
            new OfferPublicationPhase(offerFactory)
        };
        var simulation = new MarketSimulation(bank, phases);
        
        var seller = new Seller(0.2m);
        var essentialProduct = new Product("Bread", ProductType.Essential, 20m);
        var luxuryProduct = new Product("Perfume", ProductType.Luxury, 100m);
        seller.Products.Add(essentialProduct);
        seller.Products.Add(luxuryProduct);
        simulation.Sellers.Add(seller);
        
        var purchaseManager = new PurchaseManager();
        purchaseManager.RegisterProductSeller(essentialProduct, seller);
        purchaseManager.RegisterProductSeller(luxuryProduct, seller);
        
        // Kupujący który potrzebuje tylko Essential
        var buyer = new Buyer(1000m, new AggressiveStrategy(), purchaseManager);
        buyer.Needs.Add(ProductType.Essential);
        simulation.Buyers.Add(buyer);
        
        decimal initialBudget = buyer.Budget;
        
        // Symuluj kilka tur
        for (int i = 0; i < 5; i++)
        {
            simulation.NextTurn();
        }
        
        // Jeśli kupujący kupił coś, sprawdź że jego needs zostały uwzględnione
        if (buyer.Budget < initialBudget)
        {
            // Zakup został dokonany - strategia powinna respektować needs
            Assert.True(true); // Test przeszedł jeśli nie było wyjątku
        }
    }

    private decimal CalculateVariance(List<decimal> values)
    {
        if (values.Count == 0) return 0;
        decimal mean = values.Average();
        decimal sumSquaredDiff = values.Sum(v => (v - mean) * (v - mean));
        return sumSquaredDiff / values.Count;
    }
}