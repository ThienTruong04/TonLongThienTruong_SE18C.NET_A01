using Microsoft.EntityFrameworkCore;
using TonLongThienTruong_SE18C.NET_A01.Data;
using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
public class SystemAccountRepository : Repository<SystemAccount>, ISystemAccountRepository
    {
   private readonly FUNewsManagementDbContext _context;

        public SystemAccountRepository(FUNewsManagementDbContext context) : base(context)
      {
     _context = context;
  }

        public async Task<SystemAccount?> GetByEmailAsync(string email)
  {
       return await _context.SystemAccounts
   .FirstOrDefaultAsync(sa => sa.AccountEmail == email);
  }

        public async Task<SystemAccount?> AuthenticateAsync(string email, string password)
        {
   return await _context.SystemAccounts
   .FirstOrDefaultAsync(sa => sa.AccountEmail == email && sa.AccountPassword == password);
  }

 public async Task<IEnumerable<SystemAccount>> SearchAccountsAsync(string? searchTerm, int? role)
   {
            var query = _context.SystemAccounts.AsQueryable();

     if (!string.IsNullOrWhiteSpace(searchTerm))
            {
     query = query.Where(sa => 
         (sa.AccountName != null && sa.AccountName.Contains(searchTerm)) ||
      (sa.AccountEmail != null && sa.AccountEmail.Contains(searchTerm)));
    }

if (role.HasValue)
      {
        query = query.Where(sa => sa.AccountRole == role.Value);
            }

  return await query.ToListAsync();
 }
    }
}
