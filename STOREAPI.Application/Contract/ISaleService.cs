using System.Collections.Generic;
using System.Threading.Tasks;
using STOREAPI.Application.DTO;
//Name of student: Yohana Montero Sanchez
//ID: 2025-0939
//Seccion: Saturdays 9am a 1
// Homewook 4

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