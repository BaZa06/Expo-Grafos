using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Grafo
{
    private Dictionary<int, List<int>> adyacencia = new Dictionary<int, List<int>>();

    public void AgregarVertice(int v)
    {
        if (!adyacencia.ContainsKey(v))
            adyacencia[v] = new List<int>();
    }

    public void AgregarArista(int origen, int destino)
    {
        if (!adyacencia.ContainsKey(origen))
            AgregarVertice(origen);
        if (!adyacencia.ContainsKey(destino))
            AgregarVertice(destino);
        adyacencia[origen].Add(destino);
    }

    public void DFS(int inicio)
    {
        HashSet<int> visitados = new HashSet<int>();
        DFSRecursivo(inicio, visitados);
    }

    private void DFSRecursivo(int vertice, HashSet<int> visitados)
    {
        visitados.Add(vertice);
        Console.WriteLine("Visitando vértice: " + vertice);

        foreach (var vecino in adyacencia[vertice])
        {
            if (!visitados.Contains(vecino))
                DFSRecursivo(vecino, visitados);
        }
    }

    static void Main()
    {
        Grafo g = new Grafo();
        g.AgregarArista(1, 2);
        g.AgregarArista(1, 3);
        g.AgregarArista(2, 4);
        g.AgregarArista(3, 5);

        Console.WriteLine("Recorrido desde el vértice 1:");
        g.DFS(1);
    }
}