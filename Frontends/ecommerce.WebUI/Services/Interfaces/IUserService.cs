using ecommerce.WebUI.Models;

namespace ecommerce.WebUI.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserDetailViewModel> GetUserInfo();
    }
}
