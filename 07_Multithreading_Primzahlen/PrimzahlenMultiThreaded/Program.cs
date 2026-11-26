using System.Diagnostics;
using PrimzahlenMultiThreaded;

const int WorkerCount = 4;
const long RangeStart = 1000000;
const long RangeEnd = 9999999;

long rangeLength = RangeEnd - RangeStart + 1;
int actualWorkerCount = (int)Math.Min(WorkerCount, rangeLength);
long baseSize = rangeLength / actualWorkerCount, remainder = rangeLength % actualWorkerCount, assignedCount = 0;
PrimeWorker[] workers = new PrimeWorker[actualWorkerCount];
Thread[] threads = new Thread[actualWorkerCount];

Console.WriteLine($"Logische Prozessoren: {Environment.ProcessorCount}");

Stopwatch totalStopwatch = Stopwatch.StartNew();
for (int i = 0; i < actualWorkerCount; i++)
{
    long start = RangeStart + assignedCount;
    assignedCount += baseSize;
    if (i < remainder)
    {
        assignedCount++;
    }
    long end = RangeStart + (assignedCount - 1);

    var worker = new PrimeWorker(i + 1, start, end);
    workers[i] = worker;
    threads[i] = new Thread(worker.CountPrimes);
}

Array.ForEach(threads, t => t.Start());
Array.ForEach(threads, t => t.Join());

long totalPrimeCount = workers.Sum(worker => worker.PrimeCount);
totalStopwatch.Stop();

Console.WriteLine($"Gesamtanzahl: {totalPrimeCount} Primzahlen");
Console.WriteLine($"Gesamtdauer: {totalStopwatch.Elapsed.TotalMilliseconds} ms");
