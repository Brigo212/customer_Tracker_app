using CustomerTrackerApp.Models;
using CustomerTrackerApp.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CustomerTrackerApp.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;

        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<PageList<Customer>> GetPagedAsync(
            string? nameFilter,
            string? vatFilter,
            string? sortOrder,
            int page,
            int pageSize)
        {
            var q = await _repo.QueryAsync();

            // Filtering
            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                q = q.Where(c => c.Name.Contains(nameFilter));
            }

            if (!string.IsNullOrWhiteSpace(vatFilter))
            {
                q = q.Where(c => c.VatNumber != null && c.VatNumber.Contains(vatFilter));
            }

            // Sorting
            switch (sortOrder)
            {
                case "name_desc":
                    q = q.OrderByDescending(c => c.Name);
                    break;

                case "vat":
                    q = q.OrderBy(c => c.VatNumber);
                    break;

                case "vat_desc":
                    q = q.OrderByDescending(c => c.VatNumber);
                    break;

                default:
                    q = q.OrderBy(c => c.Name);
                    break;
            }

            // Paging
            return await PageList<Customer>.CreateAsync(q.AsNoTracking(), page, pageSize);
        }

        public async Task<Customer?> GetAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<bool> AddOrUpdateAsync(Customer input)
        {
           
            if (input.Id == 0)
            {
                await _repo.AddAsync(input);
            }
            else
            {
                var existing = await _repo.GetByIdAsync(input.Id);
                if (existing == null)
                {
                    return false;
                }

                existing.Name = input.Name;
                existing.Address = input.Address;
                existing.Telephone = input.Telephone;
                existing.ContactPersonName = input.ContactPersonName;
                existing.ContactPersonEmail = input.ContactPersonEmail;
                existing.VatNumber = input.VatNumber;

                await _repo.UpdateAsync(existing);
            }

            await _repo.SaveAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
            {
                return false;
            }

            await _repo.DeleteAsync(existing);
            await _repo.SaveAsync();
            return true;
        }
    }
}
