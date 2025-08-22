public interface IProductService
{
    public Task<Tuple<int, List<ProductSearchResponseDto>>> GetProducts(ProductSearchrequestDto dto);
    Task<ProductSearchResponseDto> SoftDeleteProduct(int id);
}