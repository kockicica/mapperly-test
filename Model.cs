namespace Model;

public class Scenario
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? AudioFileName { get; set; }
    public string? AudioFilePath { get; set; }

    public List<ScenarioAction>? Actions { get; set; }
}

public class ScenarioAction
{
    public Guid Id { get; set; }
    public string? Name { get; set; } = null!;
    public string? Type { get; set; } = null!;
    public bool? Required { get; set; }
    public int? Duration { get; set; }
    public Dictionary<string, object>? Params { get; set; }
}
