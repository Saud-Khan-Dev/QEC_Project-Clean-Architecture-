using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IUserRepository;

public interface IUserRepository
{

  Task<User?> GetUserByIdAsync(int organizationId, int userId);
  Task<User?> GetSuperUserByIdAsync(int userId);
  Task<User?> GetSuperUserByEmail(string email);
  Task<User?> GetFacultyByIdAsync(int organizationId, int facultyId);
  Task<User?> GetAdminByIdAsync(int organizationId, int adminId);
  Task<User?> GetStudentByIdAsync(int organizationId, int studentId);
  Task<User?> GetUserByEmpId(int organizationId, string employeeId);
  Task<User?> GetStudentByEmail(int organizationId, string email);
  Task<User?> GetStaffByEmail(int organizationId, string email);
  Task<List<User>> GetAllFacultiesByOrgId(int organizationId);
  Task<List<User>> GetAllStudentsByOrgId(int organizationId);
  Task<User> AddAsync(User user);
  Task<User> UpdateUser(User user);
  Task<bool> RemoveUser(int organizationId, int userId);
  Task SaveChangesInUserTable();
}