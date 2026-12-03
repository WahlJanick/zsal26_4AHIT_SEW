using System.Threading;

var wien = new Lager("Wien", 1000);
var linz = new Lager("Linz", 1000);

var t1 = new Thread(() =>
{
    for (int i = 0; i < 10000; i++)
    {
        wien.UmbuchenNach(linz, 1);
    }
});

var t2 = new Thread(() =>
{
    for (int i = 0; i < 10000; i++)
    {
        linz.UmbuchenNach(wien, 1);
    }
});

t1.Start();
t2.Start();
t1.Join();
t2.Join();

Console.WriteLine($"Wien: {wien.Bestand}, Linz: {linz.Bestand}");

class Lager
{
    private static long _letzteId;
    private readonly long _id = Interlocked.Increment(ref _letzteId);
    private readonly object _sperre = new();
    private int bestand;

    public string Name { get; }
    public Lager(string name, int bestand)
    {
        Name = name;
        this.bestand = bestand;
    }

    public int Bestand { get { lock (_sperre) return bestand; } }

    public void UmbuchenNach(Lager ziel, int menge)
    {
        bool quelleZuerst = _id < ziel._id;
        Lager erstes = quelleZuerst ? this : ziel;
        Lager zweites = quelleZuerst ? ziel : this;

        lock (erstes._sperre)
        {
            lock (zweites._sperre)
            {
                if (bestand < menge) return;

                bestand -= menge;
                ziel.bestand += menge;
            }
        }
    }
}
