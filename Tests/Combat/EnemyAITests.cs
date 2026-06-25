using RuptureBroken.Combat;
using Xunit;

namespace RuptureBroken.Tests.Combat;

public class EnemyAITests
{
    private static bool AlwaysWalkable(GridCell _) => true;

    [Fact]
    public void NextStep_MoveEmDirecaoAoJogador()
    {
        var enemy = new GridCell(0, 0);
        var player = new GridCell(3, 3);
        var next = EnemyAI.NextStep(enemy, player, AlwaysWalkable);
        // O próximo passo deve ser mais próximo do jogador que a posição inicial
        long dxBefore = enemy.X - player.X, dyBefore = enemy.Y - player.Y;
        long distBefore = dxBefore * dxBefore + dyBefore * dyBefore;
        long dxAfter = next.X - player.X, dyAfter = next.Y - player.Y;
        long distAfter = dxAfter * dxAfter + dyAfter * dyAfter;
        Assert.True(distAfter < distBefore, $"Expected next {next} closer to {player} than {enemy}");
    }

    [Fact]
    public void NextStep_EvitaTilesNaoPassaveis()
    {
        var enemy = new GridCell(0, 0);
        var player = new GridCell(3, 3);
        // Bloquear a diagonal (1,1) que seria o caminho mais curto
        bool IsWalkable(GridCell c) => !(c.X == 1 && c.Y == 1);
        var next = EnemyAI.NextStep(enemy, player, IsWalkable);
        // Não deve escolher (1,1)
        Assert.False(next.X == 1 && next.Y == 1, "Should not step onto blocked tile (1,1)");
        // Deve ser diferente da posição atual (encontrou alternativa passável)
        Assert.NotEqual(enemy, next);
    }

    [Fact]
    public void NextStep_SemVizinhoPassavel_RetornaPropriaCelula()
    {
        var enemy = new GridCell(5, 5);
        var player = new GridCell(8, 8);
        // Todos os vizinhos bloqueados
        bool NoneWalkable(GridCell _) => false;
        var next = EnemyAI.NextStep(enemy, player, NoneWalkable);
        Assert.Equal(enemy, next);
    }

    [Fact]
    public void IsAdjacentTo_DiagonalContaComoAdjacente()
    {
        var a = new GridCell(0, 0);
        var b = new GridCell(1, 1);
        Assert.True(EnemyAI.IsAdjacentTo(a, b));
    }

    [Fact]
    public void IsAdjacentTo_MesmaCelula_RetornaFalso()
    {
        var a = new GridCell(2, 2);
        Assert.False(EnemyAI.IsAdjacentTo(a, a));
    }

    [Fact]
    public void IsAdjacentTo_DoisTilesDeDistancia_RetornaFalso()
    {
        var a = new GridCell(0, 0);
        var b = new GridCell(2, 0);
        Assert.False(EnemyAI.IsAdjacentTo(a, b));
    }
}
