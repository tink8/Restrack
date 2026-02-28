namespace RestrackEntityLibrary.Entities;

public class ResultType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<ScientificResult> ScientificResults { get; set; } = new List<ScientificResult>();
}