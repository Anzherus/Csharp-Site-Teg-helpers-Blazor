using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Services.ProductService;

namespace Web_353501_Slusar.UI.Controllers;

/// <summary>
/// Контроллер для работы с корзиной заказов
/// </summary>
public class CartController : Controller
{
    private readonly IProductService _productService;
    private readonly Cart _cart;

    public CartController(IProductService productService, Cart cart)
    {
        _productService = productService;
        _cart = cart;
    }

    /// <summary>
    /// Добавить блюдо в корзину
    /// </summary>
    [Authorize]
    [Route("[controller]/add/{id:int}")]
    public async Task<ActionResult> Add(int id, string returnUrl)
    {
        try
        {
            // Добавляем таймаут для запроса
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var data = await _productService.GetProductByIdAsync(id);
            
            if (data.Successfull && data.Data != null)
            {
                _cart.AddToCart(data.Data);
            }
        }
        catch (Exception ex)
        {
            // Логируем ошибку, но не прерываем выполнение
            Console.WriteLine($"Error adding to cart: {ex.Message}");
        }
        
        return Redirect(returnUrl ?? "/Product/Index");
    }

    /// <summary>
    /// Удалить блюдо из корзины
    /// </summary>
    [Authorize]
    [Route("[controller]/remove/{id:int}")]
    public IActionResult Remove(int id, string returnUrl)
    {
        _cart.RemoveItems(id);
        return Redirect(returnUrl);
    }

    /// <summary>
    /// Увеличить количество товара на 1
    /// </summary>
    [Authorize]
    [Route("[controller]/increment/{id:int}")]
    public IActionResult Increment(int id, string returnUrl)
    {
        _cart.Increment(id);
        return Redirect(returnUrl);
    }

    /// <summary>
    /// Уменьшить количество товара на 1
    /// </summary>
    [Authorize]
    [Route("[controller]/decrement/{id:int}")]
    public IActionResult Decrement(int id, string returnUrl)
    {
        _cart.Decrement(id);
        return Redirect(returnUrl);
    }

    /// <summary>
    /// Просмотр корзины
    /// </summary>
    [Authorize]
    [Route("[controller]")]
    public IActionResult Index()
    {
        return View(_cart);
    }

    /// <summary>
    /// Очистить корзину
    /// </summary>
    [Authorize]
    [HttpPost]
    [Route("[controller]/clear")]
    public IActionResult Clear(string returnUrl)
    {
        _cart.ClearAll();
        return Redirect(returnUrl);
    }
}
