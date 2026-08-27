using SQLite;

namespace BookShelf.Models;

public class BookSearchItem
{
    [PrimaryKey, AutoIncrement]
    public int Key { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string FirstPublishYear { get; set; } = string.Empty;
    public string CoverId { get; set; } = string.Empty;
}
