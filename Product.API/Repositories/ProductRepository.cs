using Microsoft.EntityFrameworkCore;
using ShopSearch.Models;

public class ProductRepository:Repository<int,ProductA>
{
    private readonly ProductDbContext _dbContext;
    public ProductRepository(ProductDbContext dbContext):base(dbContext)
    {
        _dbContext=dbContext;
    }

    public async override Task<IEnumerable<ProductA>> GetAll()
    {
        var products = await _dbContext.Products.Where(p => p.IsActive).ToListAsync();
        return products;
    }

    public async override Task<ProductA> GetByKey(int Key)
    {
        var product = await _dbContext.Products.SingleOrDefaultAsync(p => p.Id == Key && p.IsActive);
        return product;
    }
}