using CSharpSemester.Lab3.Entities;

namespace CSharpSemester.Lab3.PlayersTables;

public class PlayersFightTable
{
    private readonly PlayersTable _table;

    public PlayersFightTable(PlayersTable playersTable)
    {
        _table = playersTable.CloneTable();
    }

    public IEntity? FindAttacker()
    {
        return _table.FindAttacker();
    }

    public IEntity? FindAttacked()
    {
        return _table.FindAttacked();
    }
}