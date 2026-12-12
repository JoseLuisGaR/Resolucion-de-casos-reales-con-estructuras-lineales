using System.Collections;

namespace SimuladorCasosReales.Estructuras;

/// <summary>Pila genérica sobre nodos enlazados (LIFO). Implementación propia, sin Stack&lt;T&gt;.</summary>
public class PilaEnlazada<T> : IEnumerable<T>
{
    private sealed class Nodo
    {
        public T Dato;
        public Nodo? Siguiente;
        public Nodo(T dato, Nodo? sig) { Dato = dato; Siguiente = sig; }
    }

    private Nodo? tope;
    public int Count { get; private set; }
    public bool IsEmpty() => tope is null;

    public void Push(T dato) { tope = new Nodo(dato, tope); Count++; }

    public T Pop()
    {
        var n = tope ?? throw new InvalidOperationException("La pila está vacía.");
        tope = n.Siguiente; Count--;
        return n.Dato;
    }

    public T Peek() => tope is null ? throw new InvalidOperationException("La pila está vacía.") : tope.Dato;

    public void Clear() { tope = null; Count = 0; }

    /// <summary>Recorre del tope hacia el fondo.</summary>
    public IEnumerator<T> GetEnumerator()
    {
        for (var n = tope; n is not null; n = n.Siguiente) yield return n.Dato;
    }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
