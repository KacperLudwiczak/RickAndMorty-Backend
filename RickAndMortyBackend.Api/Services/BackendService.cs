namespace RickAndMortyBackend.Api.Services;

using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using RickAndMortyBackend.Api.Entities;
using RickAndMortyBackend.Api.DTOs;

public interface IBackendService
{
    Task<List<SearchResult>> SearchAsync(string term, int? limit);
    Task<List<PairResult>> GetTopPairsAsync(int? min, int? max, int limit);
}

public class BackendService : IBackendService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    public BackendService(HttpClient httpClient, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://rickandmortyapi.com/api/");
        _cache = cache;
    }

    public async Task<List<SearchResult>> SearchAsync(string term, int? limit)
    {
        var results = new List<SearchResult>();

        var characters = await FetchPagesAsync<Character>($"character/?name={term}");
        var locations = await FetchPagesAsync<Location>($"location/?name={term}");
        var episodes = await FetchPagesAsync<Episode>($"episode/?name={term}");

        results.AddRange(characters.Select(character => new SearchResult { Name = character.Name, Type = "character", Url = character.Url }));
        results.AddRange(locations.Select(location => new SearchResult { Name = location.Name, Type = "location", Url = location.Url }));
        results.AddRange(episodes.Select(episode => new SearchResult { Name = episode.Name, Type = "episode", Url = episode.Url }));

        return limit.HasValue ? results.Take(limit.Value).ToList() : results;
    }

    public async Task<List<PairResult>> GetTopPairsAsync(int? min, int? max, int limit)
    {
        var allPairs = await _cache.GetOrCreateAsync("TopPairs", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1); 
            return await CalculateAllPairsAsync();
        });

        var query = allPairs!.AsEnumerable();
        if (min.HasValue) query = query.Where(p => p.Episodes >= min.Value);
        if (max.HasValue) query = query.Where(p => p.Episodes <= max.Value);

        return query.Take(limit).ToList();
    }

    private async Task<List<PairResult>> CalculateAllPairsAsync()
    {
        var episodes = await FetchPagesAsync<Episode>("episode");
        var characters = await FetchPagesAsync<Character>("character");
        var charactersDictionary = characters.ToDictionary(character => character.Url, character => character);
        var pairCounts = new Dictionary<string, int>();

        foreach (var episode in episodes)
        {
            var urls = episode.Characters.OrderBy(url => url).ToList();
            for (int i = 0; i < urls.Count; i++)
            {
                for (int j = i + 1; j < urls.Count; j++)
                {
                    var key = $"{urls[i]}|{urls[j]}";
                    if (!pairCounts.ContainsKey(key)) pairCounts[key] = 0;
                    pairCounts[key]++;
                }
            }
        }

        return pairCounts
            .Select(pair => 
            {
                var urls = pair.Key.Split('|');
                return new PairResult
                {
                    Character1 = new CharacterDto { Name = charactersDictionary.GetValueOrDefault(urls[0])?.Name ?? "Unknown", Url = urls[0] },
                    Character2 = new CharacterDto { Name = charactersDictionary.GetValueOrDefault(urls[1])?.Name ?? "Unknown", Url = urls[1] },
                    Episodes = pair.Value
                };
            })
            .OrderByDescending(pair => pair.Episodes)
            .ToList();
    }

    private async Task<List<T>> FetchPagesAsync<T>(string url)
    {
        var results = new List<T>();

        while (!string.IsNullOrEmpty(url))
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) break;
            var data = await response.Content.ReadFromJsonAsync<Page<T>>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (data?.Results != null) results.AddRange(data.Results);      
            url = data?.Info?.Next?.Replace("https://rickandmortyapi.com/api/", "");
        }
        
        return results;
    }
}