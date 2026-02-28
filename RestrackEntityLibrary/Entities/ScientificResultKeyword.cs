namespace RestrackEntityLibrary.Entities;

public class ScientificResultKeyword
{
    // composite PK (podešava se u DbContext Fluent API)
    public int ScientificResultId { get; set; }
    public ScientificResult? ScientificResult { get; set; }

    public int SearchKeywordId { get; set; }
    public SearchKeyword? SearchKeyword { get; set; }
}