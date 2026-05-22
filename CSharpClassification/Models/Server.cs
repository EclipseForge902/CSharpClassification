namespace CSharpClassification.Models;

internal class Server
{
    public enum ServerType
    {
        DATABASE,
        WEB
    }
    
    public double CPU { get; init; }
    public double RAM { get; init; }
    public ServerType Type { get; set; }
}