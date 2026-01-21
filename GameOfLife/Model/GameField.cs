namespace GameOfLife.Model;

/// <summary>
/// Игровое поле. Игра<br/>
/// Содержит в себе состояние игры, поле клеток x на y.
/// Содержит также метод для получения количества живых клеток в радиусе выбранной.
/// </summary>
public class GameField
{
    public Cell[,] Field { get; set; }

    /// <summary>
    /// Без логики, функциональность еще не была реализована.
    /// </summary>
    private GameStatus GameStatus { get; set; }

    /// <summary>
    /// Конструктор принимает количество строк и столбцов для игрового поля.
    /// Инициализирует каждую клетку с состоянием Dead
    /// </summary>
    /// <param name="rows">int</param>
    /// <param name="columns">int</param>
    public GameField(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;
        Field = new Cell[rows, columns];
        for (var i = 0; i < Rows; i++)
        {
            for (var j = 0; j < Columns; j++)
            {
                Field[i, j] = new Cell(CellState.Dead);
            }
        }
        GameStatus = GameStatus.Running;
    }

    public int Rows { get; }

    public int Columns { get; }

    /// <summary>
    /// Метод для подсчета живых клеток, вокруг выбранной.
    /// </summary>
    /// <param name="point">Point2D - выбранная клетка</param>
    /// <returns>int - количество живых клеток вокруг</returns>
    public int CountOfLivingCellsAround(Point2D point)
    {
        
        // [] [] [] [] []
        // [] [] [] [] []
        // [] [] [] [] []
        // [] [] [] [] []
        // [] [] [] [] []
        var countLiving = 0;
        //Проверка центральных клеток
        if (point.X >= 1 && point.Y >= 1 && point.X < Rows - 1 && point.Y < Columns - 1)
        {
            countLiving = CountOfLivingCellsRange(point.X - 1, point.X + 1, point.Y - 1, point.Y + 1, point);
        }
        // Проверка левого верхнего угла
        else if (point.X == 0 && point.Y == 0)
        {
            countLiving = CountOfLivingCellsRange(point.X, point.X + 1, point.Y, point.Y + 1, point);
        }
        //Проверка правого верхнего угла
        else if (point.X == 0 && point.Y == Columns - 1)
        {
            countLiving = CountOfLivingCellsRange(point.X, point.X + 1, point.Y - 1, point.Y, point);
        }
        //Проверка нижнего левого угла
        else if (point.X == Columns - 1 && point.Y == 0)
        {
            countLiving = CountOfLivingCellsRange(point.X - 1, point.X, point.Y, point.Y + 1, point);
        }
        //Проверка правого нижнего угла
        else if (point.X == Columns - 1 && point.Y == Rows - 1)
        {
            countLiving = CountOfLivingCellsRange(point.X - 1, point.X, point.Y - 1, point.Y, point);
        }
        //Проверка левой плоскости без углов
        else if (point.X >= 1 && point.X < Rows - 1 && point.Y == 0)
        {
            countLiving = CountOfLivingCellsRange(point.X - 1, point.X + 1, point.Y, point.Y + 1, point);
        }
        //Проверка верхней плоскости без углов
        else if (point.X == 0 && point.Y >= 1 && point.Y < Columns - 1)
        {
            countLiving = CountOfLivingCellsRange(point.X, point.X + 1, point.Y - 1, point.Y + 1, point);
        }
        //Проверка правой плоскости без углов
        else if (point.Y == Columns - 1 && point.X >= 1 && point.X < Rows - 1)
        {
            countLiving = CountOfLivingCellsRange(point.X - 1, point.X + 1, point.Y - 1, point.Y, point);
        }
        //Проверка нижний плоскости без углов
        else if (point.X == Rows - 1 && point.Y >= 1 && point.Y < Columns - 1)
        {
            countLiving = CountOfLivingCellsRange(point.X - 1, point.X, point.Y - 1, point.Y + 1, point);
        }
        
        return countLiving;
    }

    /// <summary>
    /// Метод принимает диапазон значений клеток, а также клетку, которую при подсчете стоит пропустить. 
    /// </summary>
    /// <param name="rowsFrom"></param>
    /// <param name="rowsTo"></param>
    /// <param name="columnsFrom"></param>
    /// <param name="columnsTo"></param>
    /// <param name="point"></param>
    /// <returns></returns>
    private int CountOfLivingCellsRange(int rowsFrom, int rowsTo, int columnsFrom, int columnsTo, Point2D point)
    {
        var countLiving = 0;
        for (var i = rowsFrom; i <= rowsTo; i++)
        {
            for (var j = columnsFrom; j <= columnsTo; j++)
            {
                if (point.X == i && point.Y == j)
                {
                    continue;
                }

                if (Field[i, j].IsAlive())
                {
                    countLiving += 1;
                }
            }
        }
        return countLiving;
    }
}