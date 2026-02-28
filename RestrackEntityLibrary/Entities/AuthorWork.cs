namespace RestrackEntityLibrary.Entities;

public class AuthorWork
{
    // composite PK (podešava se u DbContext Fluent API)
    public int ScientificResultId { get; set; }
    public ScientificResult? ScientificResult { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public int AuthorOrder { get; set; }  // 1,2,3...
    public string? Role { get; set; }     // "Author", "Editor", ...
}