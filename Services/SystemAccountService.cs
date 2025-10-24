using TonLongThienTruong_SE18C.NET_A01.Models;
using TonLongThienTruong_SE18C.NET_A01.Repositories;

namespace TonLongThienTruong_SE18C.NET_A01.Services
{
    public class SystemAccountService : ISystemAccountService
    {
   private readonly ISystemAccountRepository _accountRepository;

 public SystemAccountService(ISystemAccountRepository accountRepository)
        {
         _accountRepository = accountRepository;
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAccountsAsync()
      {
   return await _accountRepository.GetAllAsync();
        }

        public async Task<SystemAccount?> GetAccountByIdAsync(short id)
        {
      return await _accountRepository.GetByIdAsync(id);
    }

 public async Task<SystemAccount?> GetAccountByEmailAsync(string email)
        {
     return await _accountRepository.GetByEmailAsync(email);
  }

 public async Task<SystemAccount?> AuthenticateAsync(string email, string password)
        {
  return await _accountRepository.AuthenticateAsync(email, password);
   }

        public async Task<IEnumerable<SystemAccount>> SearchAccountsAsync(string? searchTerm, int? role)
 {
       return await _accountRepository.SearchAccountsAsync(searchTerm, role);
        }

        public async Task CreateAccountAsync(SystemAccount account)
  {
   await _accountRepository.AddAsync(account);
}

        public async Task UpdateAccountAsync(SystemAccount account)
   {
  await _accountRepository.UpdateAsync(account);
        }

   public async Task DeleteAccountAsync(short id)
     {
        await _accountRepository.DeleteAsync(id);
 }

        public async Task<bool> AccountExistsAsync(short id)
        {
     return await _accountRepository.ExistsAsync(id);
        }
    }
}
