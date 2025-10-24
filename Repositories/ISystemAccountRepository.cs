using TonLongThienTruong_SE18C.NET_A01.Models;

namespace TonLongThienTruong_SE18C.NET_A01.Repositories
{
    public interface ISystemAccountRepository : IRepository<SystemAccount>
    {
   Task<SystemAccount?> GetByEmailAsync(string email);
        Task<SystemAccount?> AuthenticateAsync(string email, string password);
        Task<IEnumerable<SystemAccount>> SearchAccountsAsync(string? searchTerm, int? role);
    }
}
