using OrderApi.Models;

namespace OrderApi.Services;

public interface IJwtTokenService
{
    LoginResponse GenerateToken(User user);
}
