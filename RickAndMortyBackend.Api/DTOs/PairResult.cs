namespace RickAndMortyBackend.Api.DTOs;

public class PairResult
{
    public CharacterDto? Character1 { get; set; }
    public CharacterDto? Character2 { get; set; }
    public int Episodes { get; set; }
}