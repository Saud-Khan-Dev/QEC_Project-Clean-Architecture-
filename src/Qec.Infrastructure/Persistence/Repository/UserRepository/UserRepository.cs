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

  public async Task<User?> GetUserByEmpId(string employeeId)
  {
    var user = await db.Users.Include(u => u.Admin).Include(u => u.Faculty).FirstOrDefaultAsync(u => u.Admin != null && u.Admin.EmployeeId == employeeId || u.Faculty != null && u.Faculty.EmployeeId == employeeId);
    if (user == null)
    {
      return null;
    }
    return user;
  }

  public async Task<User?> GetUserByIdAsync(int userId)
  {
    var user = await db.Users.Include(u => u.Admin).Include(u => u.Faculty).Include(u => u.Student).FirstOrDefaultAsync(u => u.Id == userId);

    if (user == null)
    {
      return null;
    }
    return user;
  }
  public async Task<User?> GetAdminByIdAsync(int adminId)
  {
    var user = await db.Users
      .Where(u => u.Admin != null && u.Admin.Id == adminId)
      .Include(u => u.Admin)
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


}