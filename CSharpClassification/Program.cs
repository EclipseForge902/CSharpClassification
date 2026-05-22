using CSharpClassification.Models;

namespace CSharpClassification;

internal static class Program
{
    private const int K = 3;
    
    private static List<Server> _servers =
    [
        new Server { CPU = 10, RAM = 2,  Type = Server.ServerType.WEB },
        new Server { CPU = 15, RAM = 3,  Type = Server.ServerType.WEB },
        new Server { CPU = 20, RAM = 2,  Type = Server.ServerType.WEB },
        new Server { CPU = 80, RAM = 32, Type = Server.ServerType.DATABASE },
        new Server { CPU = 90, RAM = 64, Type = Server.ServerType.DATABASE },
        new Server { CPU = 75, RAM = 16, Type = Server.ServerType.DATABASE }
    ];
    
    public static void Main(string[] args)
    {
        Server newServer = new Server() { CPU = 48, RAM = 2 };
        Console.WriteLine($"\nNouveau serveur détecté -> CPU: {newServer.CPU}%, RAM: {newServer.RAM}Go");
        
        List<DataPoint> orderedNeighbor = _servers
            .Select(s => 
                new DataPoint(
                    s,
                    Math.Sqrt(
                        Math.Pow(s.CPU - newServer.CPU, 2) 
                        + Math.Pow(s.RAM - newServer.RAM, 2)
                    )
                )
            )
            .OrderBy(v => v.Distance)
            .ToList();

        List<DataPoint> nearestNeighbors = orderedNeighbor.Take(K).ToList();
        Console.WriteLine($"Recherche des {K} voisins les plus proches...");
        nearestNeighbors.ForEach(v => 
            Console.WriteLine($"- Voisin de type '{v.Server.Type}' (Distance: {v.Distance:F2})")
        );

        Server.ServerType prediction = nearestNeighbors
            .GroupBy(v => v.Server.Type)
            .OrderByDescending(g => g.Count())
            .First()
            .Key;

        Console.WriteLine($"🔮 PRÉDICTION DE L'IA : C'est un '{prediction.ToString()}' !");
    }
}