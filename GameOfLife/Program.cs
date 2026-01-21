using GameOfLife.Model;
using GameOfLife.View;

namespace GameOfLife;

public class Program
{
    public static void Main(string[] args)
    {
        //Проверки частных случаев
        List<Point2D> startingAliveCells = [];
        
        //Левый верхний угол
        // startingAliveCells.Add(new Point2D(0, 0));
        // startingAliveCells.Add(new Point2D(0, 1));
        // startingAliveCells.Add(new Point2D(1, 0));
        // startingAliveCells.Add(new Point2D(1, 1));
        
        startingAliveCells.Add(new Point2D(2, 0));
        
        
        var gameLogic = new GameLogic(startingAliveCells);
        var consoleView = new ConsoleView();

        var generation = 0;

        while (true)
        {
            Console.WriteLine($"---------- Поколение {generation} -----------");
            consoleView.View(gameLogic.GetGameField());
            
            if (gameLogic.Update() == GameStatus.Stopped)
            {
                break;
            }
            
            generation++;
        }
        
        Console.WriteLine($"Игра окончена по прошествию {generation} поколений!");
        Console.WriteLine("Финальное поколение:");
        consoleView.View(gameLogic.GetGameField());
    }
}

