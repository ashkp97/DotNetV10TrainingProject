using System.IdentityModel.Tokens.Jwt;
using Microsoft.EntityFrameworkCore;

public class AuthService:IAuthenticationService
{
    private readonly ProductDbContext _dbContext;
    private readonly ITokenService _tokenService;

    public AuthService(ProductDbContext dbContext, ITokenService tokenService)
    {
        _dbContext = dbContext;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto> Login(LoginRequestDto dto)
    {
        var user = await _dbContext.AppUsers
             .Where(u => u.Username == dto.Username && u.IsActive)
             .FirstOrDefaultAsync();

        if (user == null || !PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
            throw new Exception("Invalid username or password.");

        var roles = await _dbContext.AppUserRoles
            .Where(ur => ur.AppUserId == user.Id)
            .Select(ur => ur.Role.Name)
            .ToListAsync();

        if(roles.Count == 0)
            roles.Add("DummyUser");

        string token = await _tokenService.CreateToken(user, roles);
        return new LoginResponseDto { AccessToken = token , Roles = roles };
    }
}