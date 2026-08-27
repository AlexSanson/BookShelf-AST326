using System.Text.Json;
using System.Text.Json.Serialization;
using BookShelf.Models;

namespace BookShelf.Services;

public class BookApiService
{
    private const string SearchUrl = "https://openlibrary.org/search.json";
    private static readonly HttpClient HttpClient = new();

    public async Task<List<BookSearchItem>> SearchBooksAsync(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return [];
        }

        var encodedSearchText = Uri.EscapeDataString(searchText.Trim());
        var requestUrl = $"{SearchUrl}?q={encodedSearchText}&fields=title,author_name,first_publish_year,cover_i&limit=20";

        using var response = await HttpClient.GetAsync(requestUrl);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var searchResponse = JsonSerializer.Deserialize<OpenLibrarySearchResponse>(json);

        return searchResponse?.Documents
            .Select(document => new BookSearchItem
            {
                Title = document.Title ?? "Unknown title",
                Author = document.AuthorNames is { Count: > 0 }
                    ? string.Join(", ", document.AuthorNames)
                    : "Unknown author",
                FirstPublishYear = document.FirstPublishYear?.ToString() ?? "Unknown",
                CoverId = document.CoverId?.ToString() ?? string.Empty
            })
            .ToList() ?? [];
    }

    private sealed class OpenLibrarySearchResponse
    {
        [JsonPropertyName("docs")]
        public List<OpenLibraryBookDocument> Documents { get; set; } = [];
    }

    private sealed class OpenLibraryBookDocument
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("author_name")]
        public List<string>? AuthorNames { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }
    }
}
