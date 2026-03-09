using System.Numerics;

namespace MyHeap
{
    public class MyHeap<T> where T : IMinMaxValue<T>, IComparable<T>
    {
        private T[] elementi;
        public int Count { get; private set; }

        public MyHeap(int numLayers=5)
        {
            elementi = new T[(int)Math.Pow(2, numLayers)];
            elementi[0] = T.MinValue;
            Count = 1;
        }
        public void Inserisci(T elemento)
        {
            int pos;
            elementi[(pos = Count++)] = elemento;
            Risali(pos);
        }

        private void Risali(int posElemento)
        {
            int parent = posElemento/2;
            if (elementi[parent].CompareTo(elementi[posElemento]) > 0 )
            {
                // parent minore
                Swap(ref elementi[parent], ref elementi[posElemento]);
                Risali(parent);
            }
        }

        private void Swap(ref T el1, ref T el2)
        {
            T temp = el1;
            el1 = el2;
            el2 = temp;
        }
        public T Rimuovi()
        {
            if (Count <= 1)
                throw new Exception();

            T ret_val = elementi[1];
            elementi[1] = elementi[--Count];

            Scendi(1);

            return ret_val;
        }

        private void Scendi(int posIniziale)
        {
            int figlio1 = posIniziale * 2;
            int figlio2 = posIniziale * 2 + 1;

            if (figlio1 >= Count)
                return;

            int posSostituire;
            if (elementi[figlio1].CompareTo(elementi[figlio2]) < 0)
            {
                posSostituire = figlio1;
            }
            else
            {
                posSostituire = figlio2;
            }

            if (elementi[posSostituire].CompareTo(elementi[posIniziale]) > 0)
            {
                return;
            }

            Swap(ref elementi[posIniziale], ref elementi[posSostituire]);

            Scendi(posSostituire);
        }
    }
}