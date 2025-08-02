using CarRentalSystemSeparation.DTOs;
using CarRentalSystemSeparation.Mappings;
using CarRentalSystemSeparation.Repositories.Interfaces;
using CarRentalSystemSeparation.Services.Interfaces;
using CarRentalSystemSeparation.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace CarRentalSystemSeparation.Services.Implementations
{
    /*public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<UserDTO> GetAll()
        {
            return _repo.GetAll().Select(u => new UserDTO
            {
                UserId = u.UserId,
                Username = u.Username,
                Role = u.Role.ToString()
            });
        }

        public UserViewModel GetById(int id) => UserMapper.ToViewModel(_repo.GetById(id));

        public void Create(UserViewModel model) => _repo.Add(UserMapper.ToEntity(model));

        public void Update(UserViewModel model) => _repo.Update(UserMapper.ToEntity(model));

        public void Delete(int id) => _repo.Delete(id);
    }*/

    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<UserDTO> GetAll()
        {
            return _repo.GetAll().Select(u => new UserDTO
            {
                UserId = u.UserId,
                Username = u.Username,
                Role = u.Role.ToString()
            });
        }

        public UserViewModel GetById(int id) => UserMapper.ToViewModel(_repo.GetById(id));

        public void Create(UserViewModel model)
        {
            var hashedPassword = Convert.ToBase64String(
                SHA256.HashData(Encoding.UTF8.GetBytes(model.Password))
            );

            var user = UserMapper.ToEntity(model, hashedPassword);
            _repo.Add(user);
        }

        public void Update(UserViewModel model)
        {
            // Normally password wouldn't be updated here; but to keep it simple:
            var hashedPassword = Convert.ToBase64String(
                SHA256.HashData(Encoding.UTF8.GetBytes(model.Password))
            );

            var user = UserMapper.ToEntity(model, hashedPassword);
            _repo.Update(user);
        }

        public void Delete(int id) => _repo.Delete(id);
    }
}
