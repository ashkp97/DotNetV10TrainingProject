
using doctor.API.Interfaces;
using ShopSearch.Models;

public class ProductService : IProductService
{
    private IRepository<int, ProductA> _repo;
    private readonly IRepository<int, Category> _categoryRepo;

    public ProductService(IRepository<int, ProductA> repo, IRepository<int, Category> categoryRepo)
    {
        _repo = repo;
        _categoryRepo = categoryRepo;
    }

    public async Task<Tuple<int, List<ProductSearchResponseDto>>> GetProducts(ProductSearchrequestDto dto)
    {
        if (dto.Page < 1 || dto.PageSize > 100 || (dto.MinPrice.HasValue && dto.MaxPrice.HasValue && dto.MinPrice > dto.MaxPrice))
            throw new Exception("Invalid search parameters.");

        var query = await _repo.GetAll();

        if (!string.IsNullOrWhiteSpace(dto.Q))
            query = query.Where(p => p.Title.ToLower().Contains(dto.Q.ToLower()) || p.Description.ToLower().Contains(dto.Q.ToLower()));

        if (dto.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == dto.CategoryId);

        if (dto.MinPrice.HasValue)
            query = query.Where(p => p.Price >= dto.MinPrice);

        if (dto.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= dto.MaxPrice);

        query = dto.OrderBy == "price"
            ? query.OrderBy(p => p.Price)
            : query.OrderByDescending(p => p.CreatedAtUtc);

        var totalCount = query.Count();
        var items = query.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToList();

        foreach (var item in items)
        {
            item.Category = await _categoryRepo.GetByKey(item.CategoryId);            
        }

        return new Tuple<int, List<ProductSearchResponseDto>>(totalCount, items.Select(p => new ProductSearchResponseDto
        {
            Id = p.Id,
            Sku = p.Sku,
            Title = p.Title,
            Description = p.Description,
            Price = p.Price,
            CategoryName = p.Category?.Name,
            CreatedAtUtc = p.CreatedAtUtc
        }).ToList());
    }

    public async Task<ProductSearchResponseDto> SoftDeleteProduct(int id)
    {
        var product = await _repo.GetByKey(id);
        if (product == null)
            throw new Exception("ProductNotFound");
        product.IsActive = false;
        var res = await _repo.Update(id, product);
        return new ProductSearchResponseDto
        {
            Id = res.Id,
            Sku = res.Sku,
            Title = res.Title,
            Description = res.Description,
            Price = res.Price,
            CreatedAtUtc = res.CreatedAtUtc
        };
    }
}