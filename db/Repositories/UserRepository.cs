using Microsoft.EntityFrameworkCore;
using VTest.Db.Entities;
using VTest.Db.Repositories.Interfaces;

namespace VTest.Db.Repositories;

public class UserRepository(Database db) : IUserRepository
{
    public async Task<int> GetOrCreateIdAsync(string token, string username)
    {
        var user = await db.Users.OrderBy(u => u.Id).FirstOrDefaultAsync(u => u.Token == token);
        if (user is null)
        {
            user = new UserEntity { Token = token, Username = username };
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

        return user.Id;
    }
}
