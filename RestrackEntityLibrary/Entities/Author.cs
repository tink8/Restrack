namespace RestrackEntityLibrary.Entities;

public class Author
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string? Orcid { get; set; }
    public string? Affiliation { get; set; }

    // M:N preko AuthorWork
    public ICollection<AuthorWork> AuthorWorks { get; set; } = new List<AuthorWork>();
}