using GameOfLife.Model;

namespace GameOfLife;

/// <summary>
/// Игровая логика "Игры в жизнь".
/// Реализует обновление состояний клеток по правилам.
/// Инициализирует GameField. Вливает в клетки изначальную жизнь.
/// </summary>
public class GameLogic
{
    
    private GameField _gameField;

    /// <summary>
    /// Конструктор по умолчанию. <br/>
    /// Количество столбцов и строк по умолчания - 10. <br/>
    /// Инициализирует игровое поле. Случайно заполняет клетки состоянием Alive.
    /// </summary>
    /// <param name="rows"></param>
    /// <param name="columns"></param>
    public GameLogic(int rows = 10, int columns = 10)
    {
        _gameField = new GameField(rows, columns);
        RandomLocationCells();
    }

    /// <summary>
    /// Конструктор с указанием стартовых живых клеток. <br/>
    /// Количество столбцов и строк по умолчания - 10. <br/>
    /// Инициализирует игровое поле. Заполняет переданный клетки состоянием Alive.
    /// </summary>
    /// <param name="points">стартовые живые клетки</param>
    /// <param name="rows"></param>
    /// <param name="columns"></param>
    public GameLogic(List<Point2D> points, int rows = 10, int columns = 10)
    {
        _gameField = new GameField(rows, columns);

        foreach (var point in points)
        {
            _gameField.Field[point.X, point.Y].State = CellState.Alive;
        }
    }
    
    /// <summary>
    /// Метод для обновления состояние клеток. По указанным правилам меняет состояние клетки. <br/>
    /// 1. Если клетка жива и у нее 2−3 живых соседа, то она остается живой, иначе умирает. <br/>
    /// 2. Если клетка мертва и у нее 3 живых соседа, то она становится живой, иначе остается мертвой.
    /// </summary>
    /// <returns></returns>
    public GameStatus Update()
    {
        for (var i = 0; i < _gameField.Rows; i++)
        {
            for (var j = 0; j < _gameField.Columns; j++)
            {
                var countAlive = _gameField.CountOfLivingCellsAround(new Point2D(i, j));

                if (countAlive is 3 or 2 or 1 or 0 or 4 or 5 or 6 or 7 or 8)
                {
                    _gameField.Field[i, j].State = countAlive switch
                    {
                        3 when !_gameField.Field[i, j].IsAlive() => CellState.Alive,
                        3 when _gameField.Field[i, j].IsAlive() => CellState.Alive,
                        2 when _gameField.Field[i, j].IsAlive() => CellState.Alive,
                        _ => CellState.Dead
                    };
                }
            }
        }
        return CheckStatusGame();
    }

    /// <summary>
    /// Случайное заполнение поля живыми клетками. <br/>
    /// Количество живых клеток в диапазоне от 1 до (количество столбцов * количество строк * 0.3). <br/>
    /// Метод не подразумевает уникальность каждой выбранной клетки для оживления.
    /// Одна клетка может 2 и более раза инициализироваться в состояние Alive
    /// </summary>
    private void RandomLocationCells()
    {
        var rnd = new Random();
        var countAlive = rnd.Next(1, (int)(_gameField.Columns * _gameField.Rows * 0.3));
        
        for (var i = 0; i < countAlive; i++)
        {
            var x = rnd.Next(0, _gameField.Columns - 1);
            var y = rnd.Next(0, _gameField.Rows - 1);
            _gameField.Field[x, y].State = CellState.Alive;
        }

    }

    /// <summary>
    /// Возвращает статус игры. При отсутствии живых клеток указывается состояние Stopped.
    /// </summary>
    /// <returns></returns>
    private GameStatus CheckStatusGame()
    {
        int countAlive = 0;
        for (var i = 0; i < _gameField.Rows; i++)
        {
            for (var j = 0; j < _gameField.Columns; j++)
            {
                if (_gameField.Field[i, j].State == CellState.Alive)
                {
                    countAlive++;
                }
            }
        }

        return countAlive > 0 ? GameStatus.Running : GameStatus.Stopped;
    }

    /// <summary>
    /// Получение игрового поля. Инкапсуляция елки
    /// </summary>
    /// <returns></returns>
    public GameField GetGameField()
    {
        return _gameField;
    }

    
}