namespace RestrackEntityLibrary.Entities;

public class SearchKeyword
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<ScientificResultKeyword> ScientificResultKeywords { get; set; } = new List<ScientificResultKeyword>();
}