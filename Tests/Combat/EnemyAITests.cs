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

    // ----- ReachableCells -----

    [Fact]
    public void ReachableCells_Budget1_RetornaOs8Vizinhos()
    {
        var origin = new GridCell(5, 5);
        var cells = EnemyAI.ReachableCells(origin, 1, AlwaysWalkable);
        Assert.Equal(8, cells.Count);              // 8 direções, custo 1
        Assert.DoesNotContain(origin, cells.Keys); // origin não é destino
        Assert.All(cells.Values, c => Assert.Equal(1, c));
    }

    [Fact]
    public void ReachableCells_RespeitaBudget()
    {
        var origin = new GridCell(0, 0);
        var cells = EnemyAI.ReachableCells(origin, 2, AlwaysWalkable);
        // Todas as células retornadas estão a no máximo 2 passos (Chebyshev)
        Assert.All(cells.Keys, c =>
            Assert.True(System.Math.Max(System.Math.Abs(c.X), System.Math.Abs(c.Y)) <= 2));
        // Uma célula a 2 passos é alcançável
        Assert.Contains(new GridCell(2, 0), cells.Keys);
    }

    [Fact]
    public void ReachableCells_NaoAtravessaParedes()
    {
        var origin = new GridCell(0, 0);
        // Parede vertical em x=1 bloqueia avanço para a direita
        bool IsWalkable(GridCell c) => c.X != 1;
        var cells = EnemyAI.ReachableCells(origin, 3, IsWalkable);
        Assert.DoesNotContain(new GridCell(2, 0), cells.Keys); // atrás da parede
        Assert.All(cells.Keys, c => Assert.NotEqual(1, c.X));
    }

    [Fact]
    public void ReachableCells_BudgetZero_Vazio()
    {
        var cells = EnemyAI.ReachableCells(new GridCell(0, 0), 0, AlwaysWalkable);
        Assert.Empty(cells);
    }

    // ----- FindPath -----

    [Fact]
    public void FindPath_AlvoAlcancavel_RetornaCaminho()
    {
        var origin = new GridCell(0, 0);
        var target = new GridCell(2, 0);
        var path = EnemyAI.FindPath(origin, target, 5, AlwaysWalkable);
        Assert.NotEmpty(path);
        Assert.Equal(target, path[^1]);          // termina no alvo
        Assert.DoesNotContain(origin, path);     // não inclui origin
        Assert.True(path.Count <= 5);            // dentro do budget
    }

    [Fact]
    public void FindPath_AlvoForaDoBudget_Vazio()
    {
        var path = EnemyAI.FindPath(new GridCell(0, 0), new GridCell(5, 0), 2, AlwaysWalkable);
        Assert.Empty(path);
    }

    [Fact]
    public void FindPath_AlvoBloqueado_Vazio()
    {
        var origin = new GridCell(0, 0);
        var target = new GridCell(3, 0);
        // Parede em x=1 e x=2 isola o alvo (incluindo diagonais)
        bool IsWalkable(GridCell c) => c.X < 1 || c.X > 2;
        var path = EnemyAI.FindPath(origin, target, 10, IsWalkable);
        Assert.Empty(path);
    }

    [Fact]
    public void FindPath_AlvoIgualOrigem_Vazio()
    {
        var p = new GridCell(2, 2);
        Assert.Empty(EnemyAI.FindPath(p, p, 5, AlwaysWalkable));
    }
}
