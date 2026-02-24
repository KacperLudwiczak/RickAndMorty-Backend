namespace RickAndMortyBackend.Api.Entities;

public class Page<T>
{
    public Info? Info { get; set; }
    public List<T> Results { get; set; } = new List<T>();
}