using ShopSearch.Models;

public interface ITokenService
{
    Task<string> CreateToken(AppUser user, IList<string> roles);
}