using System.Net.Http;
using System.Net.Http.Json;

public class RegionService
{
    private readonly HttpClient _httpClient;

    public RegionService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Region>> GetAllRegionsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<Region>>("https://localhost:5001/api/regions");
    }
}
