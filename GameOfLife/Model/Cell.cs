namespace GameOfLife.Model;

/// <summary>
/// Клетка - основная единица игры в жизнь. Может быть в двух состояниях: <br/>
/// 1. Жива <br/>
/// 2. Мертва <br/>
/// </summary>
public class Cell
{
    public Cell()
    {
    }

    /// <summary>
    /// Конструктор для клетки, по умолчания значение состояние - Dead. <br/>
    /// Имеется непредвиденное действие. Если не указать подробно какой конструктор использовать.
    /// Использоваться будет пустой. По умолчанию в таком случае состояние будет Alive
    /// </summary>
    /// <param name="state">CellState</param>
    public Cell(CellState state = CellState.Dead)
    {
        State = state;
    }
    
    public CellState State { get; set; }

    /// <summary>
    /// Свойство для получения bool значения, в состоянии ли Alive клетка.
    /// </summary>
    /// <returns>bool State == CellState.Alive</returns>
    public bool IsAlive()
    {
        return State == CellState.Alive;
    }
}