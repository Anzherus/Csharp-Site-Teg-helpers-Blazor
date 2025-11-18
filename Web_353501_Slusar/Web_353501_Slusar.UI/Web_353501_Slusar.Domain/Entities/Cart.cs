namespace Web_353501_Slusar.Domain.Entities;

/// <summary>
/// Корзина заказов
/// </summary>
public class Cart
{
    /// <summary>
    /// Список объектов в корзине
    /// key - идентификатор объекта
    /// </summary>
    public Dictionary<int, CartItem> CartItems { get; set; } = new();

    /// <summary>
    /// Добавить объект в корзину
    /// </summary>
    /// <param name="dish">Добавляемый объект</param>
    public virtual void AddToCart(Dish dish)
    {
        if (CartItems.ContainsKey(dish.Id))
        {
            CartItems[dish.Id].Count++;
        }
        else
        {
            CartItems[dish.Id] = new CartItem
            {
                Item = dish,
                Count = 1
            };
        }
    }

    /// <summary>
    /// Удалить объект из корзины
    /// </summary>
    /// <param name="id">id удаляемого объекта</param>
    public virtual void RemoveItems(int id)
    {
        CartItems.Remove(id);
    }

    /// <summary>
    /// Увеличить количество товара на 1
    /// </summary>
    /// <param name="id">id товара</param>
    public virtual void Increment(int id)
    {
        if (CartItems.ContainsKey(id) && CartItems[id] != null)
        {
            CartItems[id].Count++;
        }
    }

    /// <summary>
    /// Уменьшить количество товара на 1. Если количество становится 0, товар удаляется из корзины
    /// </summary>
    /// <param name="id">id товара</param>
    public virtual void Decrement(int id)
    {
        if (CartItems.ContainsKey(id) && CartItems[id] != null)
        {
            CartItems[id].Count--;
            if (CartItems[id].Count <= 0)
            {
                CartItems.Remove(id);
            }
        }
    }

    /// <summary>
    /// Очистить корзину
    /// </summary>
    public virtual void ClearAll()
    {
        CartItems.Clear();
    }

    /// <summary>
    /// Количество объектов в корзине
    /// </summary>
    public int Count
    {
        get => CartItems
            .Where(item => item.Value != null)
            .Sum(item => item.Value.Count);
    }

    /// <summary>
    /// Общее количество калорий
    /// </summary>
    public double TotalCalories
    {
        get => CartItems
            .Where(item => item.Value?.Item != null)
            .Sum(item => item.Value.Item.Calories * item.Value.Count);
    }
}
