using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Extensions;
using System.Text.Json.Serialization;
using CartEntity = Web_353501_Slusar.Domain.Entities.Cart;

namespace Web_353501_Slusar.UI.Services.CartService;

/// <summary>
/// Корзина заказов, хранящаяся в сессии
/// </summary>
public class SessionCart : CartEntity
{
    private readonly ISession _session;
    private const string CartSessionKey = "cart";

    [JsonConstructor]
    public SessionCart()
    {
        _session = null!;
    }

    public SessionCart(ISession session)
    {
        _session = session;
        // Загружаем корзину из сессии при создании
        var cart = _session.Get<CartEntity>(CartSessionKey);
        if (cart != null)
        {
            CartItems = cart.CartItems;
        }
    }

    /// <summary>
    /// Сохранить корзину в сессии
    /// </summary>
    private void SaveCart()
    {
        _session.Set(CartSessionKey, this);
    }

    /// <summary>
    /// Добавить объект в корзину
    /// </summary>
    public override void AddToCart(Dish dish)
    {
        base.AddToCart(dish);
        SaveCart();
    }

    /// <summary>
    /// Удалить объект из корзины
    /// </summary>
    public override void RemoveItems(int id)
    {
        base.RemoveItems(id);
        SaveCart();
    }

    /// <summary>
    /// Увеличить количество товара на 1
    /// </summary>
    public override void Increment(int id)
    {
        base.Increment(id);
        SaveCart();
    }

    /// <summary>
    /// Уменьшить количество товара на 1
    /// </summary>
    public override void Decrement(int id)
    {
        base.Decrement(id);
        SaveCart();
    }

    /// <summary>
    /// Очистить корзину
    /// </summary>
    public override void ClearAll()
    {
        base.ClearAll();
        SaveCart();
    }

    /// <summary>
    /// Фабричный метод для создания SessionCart
    /// </summary>
    public static CartEntity GetCart(IServiceProvider services)
    {
        var session = services.GetRequiredService<IHttpContextAccessor>()
            .HttpContext?.Session;
        
        return session == null ? new CartEntity() : new SessionCart(session);
    }
}
