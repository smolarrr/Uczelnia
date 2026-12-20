class Hero
(
    string Name,
    string ClassName,
    string Race,
    IReadOnlyList<string> Skills,
    int Health,
    int Strength,
    int Agility,
    int Intelligence)
{
    public string Name { get; init; } = Name;
    public string ClassName { get; init; } = ClassName;
    public string Race { get; init; } = Race;
    public IReadOnlyList<string> Skills { get; init; } = Skills;
    public int Health { get; init; } = Health;
    public int Strength { get; init; } = Strength;
    public int Agility { get; init; } = Agility;
    public int Intelligence { get; init; } = Intelligence;
    
}