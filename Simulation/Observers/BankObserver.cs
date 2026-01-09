namespace Observers;

using System;
using Market;

public class BankObserver : IObserver<InflationData>
{
    public InflationData? LastInflationData { get; private set; }

    public void OnNext(InflationData value)
    {
        LastInflationData = value;
        // Logika: np. trigger do aktualizacji cen bądź strategii (w symulacji wywoływane przez seller/buyer)
    }
    public void OnError(Exception error) { }
    public void OnCompleted() { }
}