using Hotels.Application.DTOs;

namespace Hotels.Application.Interfaces;

public interface IAuthService
{
    LoginResponse? Login(LoginRequest request);
}
