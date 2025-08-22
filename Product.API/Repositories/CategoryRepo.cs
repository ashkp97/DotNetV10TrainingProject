using Microsoft.EntityFrameworkCore;
using ShopSearch.Models;

public class CategoryRepo : Repository<int, Category>
{
    private readonly ProductDbContext _dbContext;

    public CategoryRepo(ProductDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async override Task<IEnumerable<Category>> GetAll()
    {
        var categories = await _dbContext.Categories.ToListAsync();
        return categories;
    }

    public async override Task<Category> GetByKey(int Key)
    {
        var category = await _dbContext.Categories.SingleOrDefaultAsync(c=>c.Id == Key);       
        return category;
    }
} 