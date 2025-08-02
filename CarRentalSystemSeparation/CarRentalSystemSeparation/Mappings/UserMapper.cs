using CarRentalSystemSeparation.Models;
using CarRentalSystemSeparation.ViewModels;

namespace CarRentalSystemSeparation.Mappings
{
    /*public static class UserMapper
    {
        public static UserViewModel ToViewModel(User user)
        {
            return new UserViewModel
            {
                UserId = user.UserId,
                Username = user.Username,
                Role = user.Role
            };
        }

        public static User ToEntity(UserViewModel model)
        {
            return new User
            {
                UserId = model.UserId,
                Username = model.Username,
                Role = model.Role,
                Password = string.Empty // set or fetch externally
            };
        }
    }*/

    public static class UserMapper
    {
        public static UserViewModel ToViewModel(User user)
        {
            return new UserViewModel
            {
                UserId = user.UserId,
                Username = user.Username,
                Role = user.Role,
                Password = string.Empty // never expose password
            };
        }

        public static User ToEntity(UserViewModel model, string hashedPassword)
        {
            return new User
            {
                UserId = model.UserId,
                Username = model.Username,
                Role = model.Role,
                Password = hashedPassword
            };
        }
    }
}
