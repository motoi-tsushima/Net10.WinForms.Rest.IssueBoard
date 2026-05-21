using System.Net.Http.Json;
using Shared.Rest.IssueBoard.Dtos;

namespace Net10.WinForms.Rest.IssueBoard;

internal class IssueApiClient
{
    private static readonly HttpClient _http = new()
    {
        BaseAddress = new Uri(AppConfig.ApiBaseUrl)
    };

    public async Task<List<IssueListItemDto>> GetAllAsync()
    {
        var result = await _http.GetFromJsonAsync<List<IssueListItemDto>>("api/issues");
        return result ?? [];
    }

    public async Task<IssueDetailDto?> GetByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<IssueDetailDto>($"api/issues/{id}");
    }

    public async Task<IssueDetailDto?> CreateAsync(IssueCreateDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/issues", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueDetailDto>();
    }

    public async Task<IssueDetailDto?> UpdateAsync(int id, IssueUpdateDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/issues/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueDetailDto>();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/issues/{id}");
        response.EnsureSuccessStatusCode();
    }
}
