namespace RuptureBroken.Character;

/// <summary>
/// Define uma perícia do Sistema Guri.
/// Usa record para igualdade estrutural — necessário para SelectedSkills.Contains(skill)
/// em RulesEngine.HasSkill (evita comparação por referência).
/// </summary>
public record SkillDefinition(string Name, int Bonus, string Description);
