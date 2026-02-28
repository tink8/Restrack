namespace RestrackEntityLibrary.Entities;

public class ResultReference
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public int? Year { get; set; }

    public string? Doi { get; set; }
    public string? Url { get; set; }

    public string Type { get; set; } = string.Empty;

    public ICollection<ScientificResultReference> ScientificResultReferences { get; set; } = new List<ScientificResultReference>();
}