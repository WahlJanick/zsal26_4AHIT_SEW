# Primzahlen parallel zählen

Öffne `PrimzahlenThreads.slnx` in Visual Studio oder starte die Konsolenanwendung aus diesem Ordner mit dem .NET-10-SDK.

```powershell
dotnet run -c Release --project PrimzahlenMultiThreaded
```

Die Konstanten `WorkerCount`, `RangeStart` und `RangeEnd` stehen oben in `Program.cs`. Mit vier Arbeitern zählt das Programm im inklusiven Intervall von 1.000.000 bis 9.999.999 insgesamt 586.081 Primzahlen. Für den kleinen Kontrolllauf setze `RangeStart` auf 1.000 und `RangeEnd` auf 9.999. Das Ergebnis ist 1.061.

## Zusatzaufgaben

Einzelmessungen für das Standardintervall im Release-Modus ohne Debugger. `Environment.ProcessorCount` meldete 16 logische Prozessoren.

| Arbeiter | Modus | Gesamtdauer |
| ---: | --- | ---: |
| 1 | Ein Arbeiter | 6.388,52 ms |
| 2 | Parallel | 3.990,07 ms |
| 4 | Parallel | 2.279,46 ms |
| 8 | Parallel | 1.591,42 ms |
| 16 | Parallel | 1.151,10 ms |
| 4 | `Join()` direkt nach `Start()` | 6.385,03 ms |

- Mit 16 Arbeitern war der Lauf rund 5,5-mal so schnell wie mit einem Arbeiter. Jeder Lauf ergab 586.081 Primzahlen.
- Bei vier parallelen Arbeitern dauerte das erste Teilintervall 1.288,39 ms und das letzte 2.274,43 ms. Bei größeren Zahlen liegt die Grenze für die Probedivision höher. Dadurch werden bei Primzahlen und bei Zahlen mit großen kleinsten Teilern mehr Teilerversuche benötigt.
- Beim Experiment mit `Join()` direkt nach `Start()` wartet der Hauptthread auf den gestarteten Thread, bevor er den nächsten startet. Die Gesamtdauer lag nahe am Lauf mit einem Arbeiter.
- In beiden Läufen mit vier Arbeitern hatten die Arbeiter-IDs 1 bis 4 die verwalteten Thread-IDs 4 bis 7. Die eigene Thread-ID bleibt auch im sequenziellen Modus sichtbar. Im parallelen Modus richtet sich die Reihenfolge der Ausgaben danach, welcher Arbeiter zuerst fertig wird.
