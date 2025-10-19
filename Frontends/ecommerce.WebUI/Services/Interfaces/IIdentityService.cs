using ecommerce.DtoLayer.IdentityDtos.LoginDtos;

namespace ecommerce.WebUI.Services.Interfaces
{
    public interface IIdentityService
    {
        Task<bool> SignIn(SignInDto signInDto);
        Task<bool> GetRefreshToken();
    }
}
