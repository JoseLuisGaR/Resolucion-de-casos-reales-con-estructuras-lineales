namespace SimuladorCasosReales.Estructuras;

/// <summary>
/// Cola de prioridad genérica implementada como montículo binario mínimo (min-heap) sobre un
/// arreglo que duplica su capacidad cuando se llena. Implementación propia, sin PriorityQueue.
/// Desempate estable: a igual prioridad sale primero el que llegó antes (FIFO).
///   Enqueue: O(log n)   Dequeue: O(log n)   Peek: O(1)
/// </summary>
public class ColaPrioridad<T>
{
    private (T dato, int prioridad, long orden)[] heap = new (T, int, long)[8];
    private long contadorLlegadas;
    public int Count { get; private set; }
    public bool IsEmpty() => Count == 0;

    /// <summary>Menor número = mayor prioridad.</summary>
    public void Enqueue(T dato, int prioridad)
    {
        if (Count == heap.Length) Array.Resize(ref heap, heap.Length * 2);
        heap[Count] = (dato, prioridad, contadorLlegadas++);
        Subir(Count++);
    }

    public T Dequeue()
    {
        if (Count == 0) throw new InvalidOperationException("La cola de prioridad está vacía.");
        T raiz = heap[0].dato;
        heap[0] = heap[--Count];
        heap[Count] = default;
        if (Count > 0) Bajar(0);
        return raiz;
    }

    public T Peek() => Count == 0 ? throw new InvalidOperationException("La cola de prioridad está vacía.") : heap[0].dato;
    public int PrioridadDelFrente() => Count == 0 ? throw new InvalidOperationException("Vacía.") : heap[0].prioridad;

    /// <summary>Elementos en el orden en que saldrían (copia ordenada, O(n log n)); no modifica la cola.</summary>
    public IEnumerable<(T dato, int prioridad)> EnOrdenDeSalida()
    {
        var copia = heap.Take(Count).ToArray();
        Array.Sort(copia, (a, b) => Menor(a, b) ? -1 : Menor(b, a) ? 1 : 0);
        foreach (var e in copia) yield return (e.dato, e.prioridad);
    }

    private static bool Menor((T dato, int prioridad, long orden) a, (T dato, int prioridad, long orden) b)
        => a.prioridad < b.prioridad || (a.prioridad == b.prioridad && a.orden < b.orden);

    private void Subir(int i)
    {
        while (i > 0)
        {
            int padre = (i - 1) / 2;
            if (!Menor(heap[i], heap[padre])) break;
            (heap[i], heap[padre]) = (heap[padre], heap[i]);
            i = padre;
        }
    }

    private void Bajar(int i)
    {
        while (true)
        {
            int izq = 2 * i + 1, der = izq + 1, menor = i;
            if (izq < Count && Menor(heap[izq], heap[menor])) menor = izq;
            if (der < Count && Menor(heap[der], heap[menor])) menor = der;
            if (menor == i) return;
            (heap[i], heap[menor]) = (heap[menor], heap[i]);
            i = menor;
        }
    }
}
