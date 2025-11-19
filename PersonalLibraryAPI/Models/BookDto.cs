namespace PersonalLibraryAPI.Models
{
    public class BookDto
    {
        public string Title { get; set; } = null!;
        public string Author { get; set; } = null!;
        public string Genre { get; set; } = null!;
        public string Location { get; set; } = null!;
    }
}
