namespace MedalsApi.Models;

public class CreateCountryDto
{
    public string Name   { get; set; } = string.Empty;
    public int    Gold   { get; set; }
    public int    Silver { get; set; }
    public int    Bronze { get; set; }
}