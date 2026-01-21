using GameOfLife.Model;

namespace GameOfLife.View;

public class ConsoleView
{
    public void View(GameField gameField)
    {
        for (var i = 0; i < gameField.Rows; i++)
        {
            for (var j = 0; j < gameField.Columns; j++)
            {
                if (gameField.Field[i, j].IsAlive())
                {
                    Console.Write("[*]");
                }
                else
                {
                    Console.Write("[ ]");
                }
            }
            Console.WriteLine();
        }
    }
}