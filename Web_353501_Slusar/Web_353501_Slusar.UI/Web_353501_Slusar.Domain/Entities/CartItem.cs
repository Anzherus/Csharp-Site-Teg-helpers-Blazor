namespace Web_353501_Slusar.Domain.Entities;

/// <summary>
/// Элемент корзины заказов
/// </summary>
public class CartItem
{
    /// <summary>
    /// Блюдо
    /// </summary>
    public Dish Item { get; set; } = null!;
    
    /// <summary>
    /// Количество
    /// </summary>
    public int Count { get; set; }
}

