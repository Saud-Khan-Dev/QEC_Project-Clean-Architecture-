using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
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
    var organization = await db.Organizations.AnyAsync(o => o.Id == organizationId);
    if (!organization)
    {
      return null;
    }
    var user = await db.Users
      .Include(u => u.Admin)
      .Include(u => u.Faculty)
      .FirstOrDefaultAsync(
        u => u.OrganizationId == organizationId && (
          u.Admin != null && u.Admin.EmployeeId == employeeId ||
          u.Faculty != null && u.Faculty.EmployeeId == employeeId
          )
          );
    if (user == null)
    {
      return null;
    }
    return user;
  }


  public async Task<User?> GetAdminByIdAsync(int organizationId, int adminId)
  {
    var organization = await db.Organizations.AnyAsync(o => o.Id == organizationId);
    if (!organization)
    {
      return null;
    }
    var user = await db.Users
      .Where(u => u.Admin != null && u.Admin.Id == adminId && u.OrganizationId == organizationId)
      .Include(u => u.Admin)
      .AsNoTracking()
      .FirstOrDefaultAsync();
    if (user == null)
    {
      return null;
    }
    return user;
  }
  public async Task<User?> GetFacultyByIdAsync(int organizationId, int facultyId)
  {
    var organization = await db.Organizations.AnyAsync(o => o.Id == organizationId);
    if (!organization)
    {
      return null;
    }
    var user = await db.Users
      .Where(u => u.Faculty != null && u.Faculty.Id == facultyId && u.OrganizationId == organizationId)
      .Include(u => u.Faculty)
      .AsNoTracking()
      .FirstOrDefaultAsync();
    if (user == null)
    {
      return null;
    }
    return user;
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
      .Where(o => o.OrganizationId == organizationId).ToListAsync();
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
}