using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Domain;

namespace Bajaj.Corporate.Events.Application.Services;

public class UsersService(ICommonRepository commonRepository)
{
    public async Task<List<User>> GetAllUserAsync()
    {
        return await commonRepository.GetAllAsync<User>();
    }

    public async Task<User?> GetUserDetailsAsync(int id)
    {
        return await commonRepository.GetDetailsAsync<User>(id);
    }

    public async Task<int> RegisterNewUserAsync(User user)
    {
        user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
        return await commonRepository.AddAsync(user);
    }

    public async Task<int> ModifyUserAsync(User user)
    {
        return await commonRepository.UpdateAsync(user);
    }

    public async Task<int> RemoveUserAsync(int id)
    {
        return await commonRepository.DeleteAsync<User>(id);
    }
}
