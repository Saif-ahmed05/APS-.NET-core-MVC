using CarRentalSystemSeparation.DTOs;
using CarRentalSystemSeparation.ViewModels;

namespace CarRentalSystemSeparation.Services.Interfaces
{
    public interface IUserService
    {
        IEnumerable<UserDTO> GetAll();
        UserViewModel GetById(int id);
        void Create(UserViewModel model);
        void Update(UserViewModel model);
        void Delete(int id);
    }
}
