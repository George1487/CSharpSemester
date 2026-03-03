using CSharpSemester.Lab3.Battles;
using CSharpSemester.Lab3.Catalogs;
using CSharpSemester.Lab3.Factories;
using CSharpSemester.Lab3.PlayersTables;
using CSharpSemester.Lab3.ResultTypes;
using CSharpSemester.Lab3.Spells;
using Xunit;

namespace CSharpSemester.Lab3.Tests;

public class FightTests
{
    [Fact]
    public void Player1_ShouldWin_WhenKillsAllEnemyEntities()
    {
        // arrange
        var catalog = new Catalog();
        catalog.AddFactory(new AngryWarriorBuildersFactoryBuilders());
        catalog.AddFactory(new ImmortalHorrorFactoryBuilders());

        var player1Table = new PlayersTable();
        player1Table.AddFromCatalog("AngryWarrior", catalog);
        player1Table.AddSpell(new StaminaPotion(), 0);
        player1Table.AddSpell(new StrengthPotion(), 0);
        var player1FightTable = new PlayersFightTable(player1Table);

        var player2Table = new PlayersTable();
        player2Table.AddFromCatalog("AngryWarrior", catalog);
        var player2FightTable = new PlayersFightTable(player2Table);

        var battle = new Battle(player1FightTable, player2FightTable);

        // action
        ResultFight result = battle.Fight();

        // assert
        Assert.IsType<ResultFight.Win>(result);
        Assert.Equal(new ResultFight.Win(1), result);
    }
}