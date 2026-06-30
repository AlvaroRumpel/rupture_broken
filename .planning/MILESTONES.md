# Milestones

## v1.0 Demo Jogavel (Shipped: 2026-06-30)

**Phases completed:** 8 phases, 34 plans, 43 tasks
**Timeline:** 2026-06-23 → 2026-06-30 (7 dias), 213 commits, ~7.1k linhas C#

**Key accomplishments:**

- Engine Godot 4.7 C#/.NET com camada POCO testável sem dependência da engine (DiceRoller, CharacterData, RulesEngine)
- Ficha de personagem completa: 4 raças + 4 classes + 5 atributos + 9 perícias, HP/Defesa calculados, wizard de criação UI de 6 passos
- Exploração isométrica 2D com aggro → combate automático
- CombatManager: iniciativa, turnos, movimento por alcance (BFS), ataque com vantagem/desvantagem, crítico/falha, IA inimiga
- 8 poderes (4 raciais + 4 de classe) integrados ao combate com cooldowns corretos
- Combate 1-vs-3 com 4 tiers de inimigo (Fraco/Médio/Forte/Chefe), 147 testes xUnit verdes
- Demo completo de ponta a ponta: save 3 slots, sprites/SFX CC0, build standalone Windows self-contained

---
