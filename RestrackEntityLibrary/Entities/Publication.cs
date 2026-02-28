namespace RestrackEntityLibrary.Entities;

public class Publication
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // npr: "Journal", "Conference", "Book", "Repository"
    public string PublicationType { get; set; } = string.Empty;

    // ISSN ili ISBN (ili oba upisana kao tekst)
    public string? IssnIsbn { get; set; }

    public ICollection<ScientificResult> ScientificResults { get; set; } = new List<ScientificResult>();
}