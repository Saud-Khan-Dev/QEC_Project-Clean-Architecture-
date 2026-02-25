using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IUserRepository;

public interface IUserRepository
{
  Task<User?> GetUserByIdAsync(int userId);
  Task<User?> GetAdminByIdAsync(int adminId);

  Task<User?> GetUserByEmpId(string employeeId);
  Task<User> AddAsync(User user);
  Task<User> UpdateUser(User user);
  Task SaveChangesInUserTable();
}