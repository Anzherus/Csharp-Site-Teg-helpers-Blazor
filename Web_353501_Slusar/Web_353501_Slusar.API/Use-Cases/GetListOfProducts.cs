using MediatR;
using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.API.Data;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;

namespace Web_353501_Slusar.API.Use_Cases;

public sealed record GetListOfProducts(
    string? categoryNormalizedName,
    int pageNo = 1,
    int pageSize = 3) : IRequest<ResponseData<ListModel<Dish>>>;

public class GetListOfProductsHandler(AppDbContext db) : 
    IRequestHandler<GetListOfProducts, ResponseData<ListModel<Dish>>>
{
    private readonly int _maxPageSize = 200;

    public async Task<ResponseData<ListModel<Dish>>> Handle(GetListOfProducts request, CancellationToken cancellationToken)
    {
        try
        {
            // Ограничиваем размер страницы
            var pageSize = Math.Min(request.pageSize, _maxPageSize);
            var pageNo = Math.Max(1, request.pageNo);

            var query = db.Dishes.Include(d => d.Category).AsQueryable();

            // Фильтрация по категории
            if (!string.IsNullOrEmpty(request.categoryNormalizedName))
            {
                query = query.Where(d => d.Category != null && d.Category.NormalizedName == request.categoryNormalizedName);
            }

            // Подсчет общего количества записей
            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            
            // Корректировка номера страницы
            pageNo = Math.Min(pageNo, totalPages);

            // Получение данных для текущей страницы
            var items = await query
                .OrderBy(d => d.Name) // Добавляем сортировку для стабильной пагинации
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var model = new ListModel<Dish>
            {
                Items = items,
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            return ResponseData<ListModel<Dish>>.Success(model);
        }
        catch (Exception ex)
        {
            return ResponseData<ListModel<Dish>>.Error($"Error retrieving dishes: {ex.Message}");
        }
    }
}
