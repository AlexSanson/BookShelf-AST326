using System.Text.Json;
using BookShelf.Services;

namespace BookShelf.Views;

public partial class BookSearchPage : ContentPage
{
    private readonly BookApiService _bookApiService = new();
    private bool _isSearching;

    public BookSearchPage()
    {
        InitializeComponent();
    }

    private async void OnSearchButtonPressed(object sender, EventArgs e)
    {
        if (_isSearching)
        {
            return;
        }

        var searchText = BookSearchBar.Text;
        if (string.IsNullOrWhiteSpace(searchText))
        {
            StatusLabel.Text = "Enter a title, author, or subject to search.";
            SearchResults.ItemsSource = null;
            return;
        }

        try
        {
            _isSearching = true;
            SearchProgress.IsRunning = true;
            SearchProgress.IsVisible = true;
            StatusLabel.Text = "Searching...";

            var books = await _bookApiService.SearchBooksAsync(searchText);

            SearchResults.ItemsSource = books;
            StatusLabel.Text = books.Count == 0
                ? "No books found."
                : $"Found {books.Count} books.";
        }
        catch (HttpRequestException)
        {
            SearchResults.ItemsSource = null;
            StatusLabel.Text = "The book search could not be completed. Check your connection and try again.";
        }
        catch (JsonException)
        {
            SearchResults.ItemsSource = null;
            StatusLabel.Text = "The book search returned an unexpected response.";
        }
        finally
        {
            SearchProgress.IsRunning = false;
            SearchProgress.IsVisible = false;
            _isSearching = false;
        }
    }
}
