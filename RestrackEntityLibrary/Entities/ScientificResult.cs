namespace RestrackEntityLibrary.Entities;

public class ScientificResult
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }

    public string? Doi { get; set; }
    public string? Summary { get; set; }

    // FK -> ResultType
    public int ResultTypeId { get; set; }
    public ResultType? ResultType { get; set; }

    // FK -> Publication (nullable jer dataset/softver/patent možda nema publication)
    public int? PublicationId { get; set; }
    public Publication? Publication { get; set; }

    // M:N veze preko join tabela
    public ICollection<AuthorWork> AuthorWorks { get; set; } = new List<AuthorWork>();
    public ICollection<ScientificResultReference> ScientificResultReferences { get; set; } = new List<ScientificResultReference>();
    public ICollection<ScientificResultKeyword> ScientificResultKeywords { get; set; } = new List<ScientificResultKeyword>();
}