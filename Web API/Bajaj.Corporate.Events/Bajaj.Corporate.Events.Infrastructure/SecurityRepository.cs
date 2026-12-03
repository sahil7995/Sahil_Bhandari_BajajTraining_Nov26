using Bajaj.Corporate.Events.Application.Contracts;
using Bajaj.Corporate.Events.Dal;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;
namespace Bajaj.Corporate.Events.Infrastructure;

public class SecurityRepository(BajaCorporateDbContext _dbContext) : ISecurityRepository
{
    public async Task<User> AuthenticateCredentials(string userName)
    {
        return await _dbContext.Users.Include(user => user.Role).SingleOrDefaultAsync(u => u.UserName == userName);
    
    
        
    }
}