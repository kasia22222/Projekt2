# Architektura Projektu - Symulacja Rynku Ekonomicznego

## 📋 Przegląd Ogólny

Projekt to **symulacja agentowa rynku ekonomicznego** z 500 kupującymi i 100 sprzedającymi. Każdy agent ma autonomiczną logikę i reaguje na warunki rynku (inflacja, ceny, dostępne oferty).

## 🏗️ Główne Komponenty

### 1. **MarketSimulation** - Jądro Symulacji
[Market/MarketSimulation.cs](Market/MarketSimulation.cs)
- Zarządza wszystkimi uczestnikami rynku
- Orkestruje tury symulacji
- Każda tura wykonuje sekwencję faz: inflacja → ceny → oferty → transakcje

### 2. **Uczestnicy Rynku**

#### **Buyer** - Kupujący
[Entities/Buyer.cs](Entities/Buyer.cs)
- Każdy ma budżet i miesięczny dochód
- Obserwuje zmiany inflacji
- Reaguje na oferty na podstawie strategii
- Trzy strategie dostępne:
  - **ConservativeStrategy**: Oszczędny, kupuje tylko niezbędne przy dobrych cenach
  - **AggressiveStrategy**: Kupi pomimo wyższych cen i inflacji
  - **LuxuryStrategy**: Zainteresowany produktami luksusowymi

#### **Seller** - Sprzedawca
[Entities/Seller.cs](Entities/Seller.cs)
- Zarządza portfolio produktów (5-100 różnych)
- Publikuje oferty z ceną i ilością
- Adaptuje ceny na podstawie popytu (czy produkty się sprzedają)
- Śledzi zyski (przychód - koszt produkcji)

#### **CentralBank** - Bank Centralny
[Market/CentralBanks.cs](Market/CentralBanks.cs)
- Zarządza inflacją (docelowo 5%)
- Może symulować:
  - **Pandemia**: Zmniejszenie inflacji do 4.25% przez określony czas
  - **Szok**: Gwałtowny wzrost inflacji do 7.5%, potem powolny spadek
- Informuje wszystkich graczy o zmianach (Observer Pattern)
- Oblicza podatki na podstawie obrotu

### 3. **Fazy Tury** - Orchestracja Symulacji

Każda tura wykonuje fazy w kolejności:

1. **InflationUpdatePhase** - Bank centralny aktualizuje inflację
2. **SellerPricingPhase** - Sprzedawcy dostosowują ceny na podstawie strategii
3. **SalaryPaymentPhase** - Co 30 tur kupujący otrzymują pensję
4. **PriceUpdatePhase** - Ceny produktów aktualizowane z inflacją i podatkami
5. **OfferPublicationPhase** - Sprzedawcy publikują nowe oferty
6. **OfferTickPhase** - Kupujący reagują na oferty i kupują

### 4. **System Zakupów**
[Services/PurchaseManager.cs](Services/PurchaseManager.cs)
- Orkestruje proces decyzji kupującego:
  1. Sprawdzenie strategii: Czy chce ten produkt?
  2. Sprawdzenie budżetu: Czy stać go?
  3. Realizacja transakcji: Zmiana budżetu, rejestracja zysku
  4. Śledzenie: Zapis do dziennika transakcji

## 💡 Kluczowe Wzorce Projektowe

### **Observer Pattern**
- Bank Centralny publikuje inflację → Kupujący i sprzedawcy otrzymują powiadomienia
- Oferty publikowane → Kupujący są powiadamiani i decydują o zakupie

### **Strategy Pattern**
- Różne strategie zakupowe (Conservative, Aggressive, Luxury)
- Różne strategie cenowe dla sprzedawców

### **Visitor Pattern**
- Umożliwia operacje na entitach bez modyfikacji ich klas
- Przykład: Zbieranie statystyk, obliczanie cen

## 📊 Przepływ Danych

```
Program.cs (Inicjalizacja)
    ↓
Tworzy: 100 sprzedawców, 500 kupujących, Bank Centralny
    ↓
MarketSimulation.NextTurn() (powtarzane 300 razy)
    ↓
Faza 1: Bank aktualizuje inflację
    ↓
Faza 2-6: Sprzedawcy dostosowują ceny, kupujący kupują
    ↓
Transakcje zapisywane, statystyki zbierane
```

## 🎯 Główny Punkt Wejścia

[Program.cs](Program.cs)
- Inicjalizuje parametry symulacji (turny, liczba agentów)
- Tworzy uczestników z losowymi parametrami
- Uruchamia pętlę główną (300 tur)
- Zbiera metryki: inflacja, zyski, transakcje

## 📈 Dane Zbierane

- **Dzieje transakcji**: Kto kupił od kogo, za ile, kiedy
- **Historia inflacji**: Zmiana inflacji przez symulację
- **Zyski sprzedawców**: Jak bogaci są sprzedawcy
- **Budżety kupujących**: Jak zmieniają się zasoby

## 🔧 Strategie Agentów

### Kupujący - Decyzja Zakupowa
```
Czy produkt pasuje do moich potrzeb?
    ↓ TAK
Czy cena jest rozsądna?
    ↓ TAK (zależy od strategii)
Czy stać mnie na zakup?
    ↓ TAK
✓ KUPUJĘ
```

### Sprzedawca - Adaptacja Ceny
```
Ile produktów sprzedałem ostatnio?
    ↓
Ile ofert się nie sprzedało?
    ↓
Zwiększ/zmniejsz cenę w następnej turze
```

## 📚 Interfejsy Kluczowe

- **IBuyingStrategy**: Logika decyzji kupującego
- **ITurnPhase**: Interfejs dla faz tury
- **IVisitor**: Pattern visitor dla operacji na entitach
- **IObserver<T>**: Observer pattern dla powiadomień
- **IOfferFactory**: Factory pattern do tworzenia ofert

## 💻 Technologie

- **C# .NET 9.0**
- **Pattern Observer** do powiadomień
- **Pattern Strategy** dla wielorakich zachowań
- **Pattern Visitor** dla rozszerzalności
- **xUnit** do testów jednostkowych

## 🧪 Testy

- **BuyerTests**: Testy strategii kupowania
- **SellerTests**: Testy adaptacji cen
- **StrategyTests**: Testy poszczególnych strategii
- **MarketStabilityTests**: Testy stabilności systemu

Testy weryfikują czy system działa prawidłowo w normalnych warunkach i pod wpływem szanów ekonomicznych.
