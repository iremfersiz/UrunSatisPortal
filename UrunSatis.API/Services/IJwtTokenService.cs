using UrunSatis.API.Models.Entities;

namespace UrunSatis.API.Services;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(ApplicationUser user, IEnumerable<string> roles);
}
