using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Services
{
    public interface ISystemAccountService
    {
        Task<IEnumerable<SystemAccount>> GetAllAccountsAsync();
  Task<SystemAccount?> GetAccountByIdAsync(short id);
        Task<SystemAccount?> GetAccountByEmailAsync(string email);
  Task<SystemAccount?> AuthenticateAsync(string email, string password);
     Task<IEnumerable<SystemAccount>> SearchAccountsAsync(string? searchTerm, int? role);
  Task CreateAccountAsync(SystemAccount account);
        Task UpdateAccountAsync(SystemAccount account);
    Task DeleteAccountAsync(short id);
        Task<bool> AccountExistsAsync(short id);
    }
}
