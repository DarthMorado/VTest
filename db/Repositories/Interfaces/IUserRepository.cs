namespace VTest.Db.Repositories.Interfaces;

public interface IUserRepository
{
    /// <summary>Returns the id of the user with this token (Google account id), creating the user if needed.</summary>
    Task<int> GetOrCreateIdAsync(string token, string username);
}
