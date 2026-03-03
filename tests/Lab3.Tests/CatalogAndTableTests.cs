using CSharpSemester.Lab3.Catalogs;
using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.Factories;
using CSharpSemester.Lab3.PlayersTables;
using CSharpSemester.Lab3.Spells;
using Xunit;

namespace CSharpSemester.Lab3.Tests;

public class CatalogAndTableTests
{
    [Fact]
    public void CatalogEntities_ShouldNotChange_WhenGotModifiedOnTable()
    {
        // arrange
        var catalog = new Catalog();
        var table = new PlayersTable();
        catalog.AddFactory(new AngryWarriorBuildersFactoryBuilders());
        IEntity warrior = catalog.CreateEntity("AngryWarrior");

        // act
        table.AddFromCatalog("AngryWarrior", catalog);
        table.AddSpell(new StaminaPotion(), 0);

        // assert
        Assert.Equal(6, warrior.Health);
    }

    [Fact]
    public void Table_ShouldNotAddEntity_WhenIsFull()
    {
        // arrange
        var catalog = new Catalog();
        var table = new PlayersTable();
        catalog.AddFactory(new AngryWarriorBuildersFactoryBuilders());

        // act
        table.AddFromCatalog("AngryWarrior", catalog);
        table.AddFromCatalog("AngryWarrior", catalog);
        table.AddFromCatalog("AngryWarrior", catalog);
        table.AddFromCatalog("AngryWarrior", catalog);
        table.AddFromCatalog("AngryWarrior", catalog);
        table.AddFromCatalog("AngryWarrior", catalog);
        table.AddFromCatalog("AngryWarrior", catalog);

        // assert
        Assert.IsType<bool>(table.AddFromCatalog("AngryWarrior", catalog), false);
    }
}