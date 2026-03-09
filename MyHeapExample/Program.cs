namespace MyHeap;

class Program
{
    static void Main(string[] args)
    {
        MyHeap<int> mh = new();

        mh.Inserisci(100);
        mh.Inserisci(50);
        mh.Inserisci(20);
        mh.Inserisci(40);

        Console.WriteLine(mh.Rimuovi());
        Console.WriteLine(mh.Rimuovi());
        Console.WriteLine(mh.Rimuovi());
        Console.WriteLine(mh.Rimuovi());
    }
}
