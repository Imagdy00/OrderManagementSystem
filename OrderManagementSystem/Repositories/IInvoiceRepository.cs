using OrderManagementSystem.Models;

namespace OrderManagementSystem.Repositories
{
    public interface IInvoiceRepository
    {
        Task<Invoice> GetByIdAsync(int invoiceId);
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task AddAsync(Invoice invoice);
        Task<int> SaveChangesAsync();
    }
}