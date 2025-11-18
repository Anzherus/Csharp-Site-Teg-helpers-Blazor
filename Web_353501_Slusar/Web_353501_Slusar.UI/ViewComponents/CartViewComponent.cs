using Microsoft.AspNetCore.Mvc;
using Web_353501_Slusar.Domain.Entities;
using CartEntity = Web_353501_Slusar.Domain.Entities.Cart;

namespace Web_353501_Slusar.UI.ViewComponents
{
	public class CartViewComponent : ViewComponent
	{
		private readonly CartEntity _cart;

		public CartViewComponent(CartEntity cart)
		{
			_cart = cart;
		}

		public IViewComponentResult Invoke()
		{
			return View(_cart);
		}
	}
}
