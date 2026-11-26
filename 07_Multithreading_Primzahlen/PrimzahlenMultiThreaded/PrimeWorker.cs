using System.Diagnostics;

namespace PrimzahlenMultiThreaded;

internal sealed class PrimeWorker(int id, long start, long end)
{
    public int Id { get; } = id;
    public long Start { get; } = start;
    public long End { get; } = end;
    public long PrimeCount { get; private set; }

    public void CountPrimes()
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        long primeCount = 0;

        for (long number = Math.Max(Start, 2); number <= End; number++)
        {
            if (IsPrime(number))
            {
                primeCount++;
            }

            if (number == End)
            {
                break;
            }
        }

        stopwatch.Stop();
        PrimeCount = primeCount;
        Console.WriteLine($"Arbeiter {Id} (Thread {Environment.CurrentManagedThreadId}): " +
            $"{Start:N0} bis {End:N0}, {PrimeCount:N0} Primzahlen, {stopwatch.Elapsed.TotalMilliseconds:N2} ms");
    }

    public static bool IsPrime(long number)
    {
        if (number < 2)
        {
            return false;
        }

        if (number % 2 == 0)
        {
            return number == 2;
        }

        for (long divisor = 3; divisor <= number / divisor; divisor += 2)
        {
            if (number % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }
}
