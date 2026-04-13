namespace Data;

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
    public Scenario Scenario { get; set; } = null!;
    public string? Name { get; set; }
    public string? Type { get; set; }
    public bool? Required { get; set; }
    public int? Duration { get; set; }
    public IDictionary<string, object>? Params { get; set; }
}
