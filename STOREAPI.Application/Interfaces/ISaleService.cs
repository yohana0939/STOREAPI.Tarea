using System.Collections.Generic;
using System.Threading.Tasks;
using STOREAPI.Application.DTO;

namespace STOREAPI.Application.Interfaces
{
    public interface ISaleService
    {
        Task<IEnumerable<SalesDTO>> GetAllAsync();
        Task<SalesDTO> GetByIdAsync(int id);
        Task CreateAsync(SalesDTO dto);
        Task UpdateAsync(SalesDTO dto);
        Task DeleteAsync(int id);
    }
}