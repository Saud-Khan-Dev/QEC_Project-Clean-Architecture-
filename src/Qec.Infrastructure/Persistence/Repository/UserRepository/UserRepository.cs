using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IUserRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.UserRepository;

public class UserRepository(ApplicationDbContext db) : IUserRepository
{
  public async Task<User> AddAsync(User user)
  {
    await db.Users.AddAsync(user);
    return user;
  }

  public async Task<User?> GetUserByEmpId(int organizationId, string employeeId)
  {
    return await db.Users
      .Include(u => u.Admin)
      .Include(u => u.Faculty)
      .FirstOrDefaultAsync(
        u => u.OrganizationId == organizationId && (
          u.Admin != null && u.Admin.EmployeeId == employeeId ||
          u.Faculty != null && u.Faculty.EmployeeId == employeeId
          )
          );
  }


  public async Task<User?> GetAdminByIdAsync(int organizationId, int adminId)
  {

    return await db.Users
      .Where(u => u.Admin != null && u.Admin.Id == adminId && u.OrganizationId == organizationId)
      .Include(u => u.Admin)
      .AsNoTracking()
      .FirstOrDefaultAsync();

  }
  public async Task<User?> GetFacultyByIdAsync(int organizationId, int facultyId)
  {

    return await db.Users
      .Where(u => u.Faculty != null && u.Faculty.Id == facultyId && u.OrganizationId == organizationId)
      .Include(u => u.Faculty)
      .AsNoTracking()
      .FirstOrDefaultAsync();

  }

  public async Task<User> UpdateUser(User user)
  {
    var updatedUser = db.Users.Update(user);
    return updatedUser.Entity;
  }

  public async Task SaveChangesInUserTable()
  {
    await db.SaveChangesAsync();
  }

  public async Task<List<User>> GetAllFacultiesByOrgId(int organizationId)
  {
    var users = await db.Users.Include(f => f.Faculty).Include(o => o.Organization)
      .Where(f => f.OrganizationId == organizationId && f.Role == Role.Faculty).ToListAsync();
    return users;
  }

  public async Task<User?> GetStudentByEmail(int organizationId, string email)
  {
    return await db.Users.Include(u => u.Student)
      .FirstOrDefaultAsync(u => u.Email == email && u.OrganizationId == organizationId);
  }
  public async Task<User?> GetStaffByEmail(int organizationId, string email)
  {
    return await db.Users.Include(u => u.Student)
      .Include(u => u.Faculty)
      .Include(u => u.Admin)
      .FirstOrDefaultAsync(u => u.Email == email && u.OrganizationId == organizationId);
  }

  public async Task<User?> GetStudentByIdAsync(int organizationId, int studentId)
  {
    return await db.Users
     .Where(u => u.Student != null && u.Student.Id == studentId && u.OrganizationId == organizationId)
     .Include(u => u.Student)
     .AsNoTracking()
     .FirstOrDefaultAsync();

  }

  public async Task<List<User>> GetAllStudentsByOrgId(int organizationId)
  {
    var users = await db.Users.Include(f => f.Student).Include(o => o.Organization)
      .Where(o => o.OrganizationId == organizationId).ToListAsync();
    return users;
  }

  public async Task<User?> GetUserByIdAsync(int organizationId, int userId)
  {
    return await db.Users.Include(u => u.Admin).Include(u => u.Student).Include(u => u.Faculty).FirstOrDefaultAsync(u => u.Id == userId && u.OrganizationId == organizationId);
  }

  public async Task<bool> RemoveUser(int organizationId, int userId)
  {
    var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.OrganizationId == organizationId);
    if (user == null)
    {
      return false;
    }

    db.Users.Remove(user);
    return true;
  }

  public async Task<User?> GetSuperUserByIdAsync(int userId)
  {
    return await db.Users.FirstOrDefaultAsync(u => u.Id == userId && u.Role == Role.SuperAdmin);
  }

  public async Task<User?> GetSuperUserByEmail(string email)
  {
    return await db.Users.FirstOrDefaultAsync(u => u.Email == email);
  }
}