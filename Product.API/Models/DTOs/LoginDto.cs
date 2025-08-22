public class LoginRequestDto
{
    public string Username { get; set; }
    public string Password { get; set; }
}

public class LoginResponseDto
{
    public List<string> Roles { get; set; }
    public string AccessToken { get; set; }
}