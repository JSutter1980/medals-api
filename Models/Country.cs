namespace MedalsApi.Models;

public class Country
{
    public int    Id     { get; set; }
    public string Name   { get; set; } = string.Empty;
    public int    Gold   { get; set; }
    public int    Silver { get; set; }
    public int    Bronze { get; set; }
}