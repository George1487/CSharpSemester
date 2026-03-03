using CSharpSemester.Lab3.Entities;
using CSharpSemester.Lab3.PlayersTables;
using CSharpSemester.Lab3.ResultTypes;

namespace CSharpSemester.Lab3.Battles;

public class Battle
{
    private readonly PlayersFightTable _playerOneTable;

    private readonly PlayersFightTable _playerTwoTable;

    public Battle(PlayersFightTable playerOne, PlayersFightTable playerTwo)
    {
        _playerOneTable = playerOne;
        _playerTwoTable = playerTwo;
    }

    public ResultFight Fight()
    {
        while (true)
        {
            bool anyAttacked = false;

            IEntity? playerOneAttacker = _playerOneTable.FindAttacker();
            if (playerOneAttacker != null)
            {
                IEntity? playerTwoTarget = _playerTwoTable.FindAttacked();
                if (playerTwoTarget == null)
                {
                    return new ResultFight.Win(1);
                }

                playerOneAttacker.Attack(playerTwoTarget);
                anyAttacked = true;
            }

            IEntity? playerTwoAttacker = _playerTwoTable.FindAttacker();
            if (playerTwoAttacker != null)
            {
                IEntity? playerOneTarget = _playerOneTable.FindAttacked();
                if (playerOneTarget == null)
                {
                    return new ResultFight.Win(2);
                }

                playerTwoAttacker.Attack(playerOneTarget);
                anyAttacked = true;
            }

            if (!anyAttacked)
            {
                return new ResultFight.Draw();
            }
        }
    }
}