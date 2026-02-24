namespace RickAndMortyBackend.Api.Entities;

public class Episode
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Url { get; set; }
    public List<string> Characters { get; set; } = new List<string>();
}