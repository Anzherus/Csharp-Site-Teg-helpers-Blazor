using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;

namespace Web_353501_Slusar.UI.Services.ProductService;

public interface IProductService
{
	Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1);
	Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo, int pageSize);
	Task<ResponseData<Dish>> GetProductByIdAsync(int id);
	Task<ResponseData<Dish>> UpdateProductAsync(int id, Dish product, IFormFile? formFile);
	Task<ResponseData<Dish>> DeleteProductAsync(int id);
	Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile);
}
