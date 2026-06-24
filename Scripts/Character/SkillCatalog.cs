using System.Collections.Generic;

namespace RuptureBroken.Character;

/// <summary>
/// Catálogo estático com as 9 perícias oficiais do Sistema Guri (D-22).
/// Single source of truth — ClassData.AvailableSkills referencia entradas desta lista.
/// NOTA D-21: "Combate" é perícia de gameplay (identificar inimigos/táticas), NÃO dá bônus em rolagens de ataque.
/// </summary>
public static class SkillCatalog
{
    public static readonly IReadOnlyList<SkillDefinition> All = new[]
    {
        new SkillDefinition("Atletismo",    1, "Força física, corrida, escalada"),
        new SkillDefinition("Furtividade",  1, "Movimento silencioso, esconder-se"),
        new SkillDefinition("Percepção",    1, "Notar perigo, achar pistas"),
        new SkillDefinition("Natureza",     1, "Sobrevivência, animais, rastreio"),
        new SkillDefinition("Conhecimento", 1, "História, magia, lendas"),
        new SkillDefinition("Influência",   1, "Persuasão, intimidação, enganação"),
        new SkillDefinition("Ofício",       1, "Ferramentas, medicina, consertos"),
        new SkillDefinition("Combate",      1, "Tática, identificar inimigos/fraquezas"),
        new SkillDefinition("Misticismo",   1, "Magia prática, rituais, fé"),
    };
}
