namespace RestrackEntityLibrary.Entities;

public class ScientificResultReference
{
    public int ScientificResultId { get; set; }
    public ScientificResult? ScientificResult { get; set; }

    public int ResultReferenceId { get; set; }
    public ResultReference? ResultReference { get; set; }
}