using Microsoft.AspNetCore.Http;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Extensions;
using CartEntity = Web_353501_Slusar.Domain.Entities.Cart;

namespace Web_353501_Slusar.UI.Services.Cart;

public class SessionCart : CartEntity
{
    private const string CartSessionKey = "cart";
    private readonly IHttpContextAccessor _contextAccessor;

    private ISession Session => _contextAccessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Session is not available.");

    public SessionCart(IHttpContextAccessor contextAccessor)
    {
        _contextAccessor = contextAccessor;

        var storedCart = _contextAccessor.HttpContext?.Session.Get<CartEntity>(CartSessionKey);
        if (storedCart?.CartItems != null)
        {
            CartItems = storedCart.CartItems;
        }
    }

    public override void AddToCart(Dish dish)
    {
        base.AddToCart(dish);
        Save();
    }

    public override void RemoveItems(int id)
    {
        base.RemoveItems(id);
        Save();
    }

    public override void Increment(int id)
    {
        base.Increment(id);
        Save();
    }

    public override void Decrement(int id)
    {
        base.Decrement(id);
        Save();
    }

    public override void ClearAll()
    {
        base.ClearAll();
        Save();
    }

    private void Save()
    {
        Session.Set(CartSessionKey, this);
    }
}

