using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using STOREAPI.Application.DTO;
using STOREAPI.Application.Interfaces;
using STOREAPI.Domain.Entities;
using STOREAPI.Domain.Interfaces;

namespace STOREAPI.Application.Services
{
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _repository;

        public SaleService(ISaleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SalesDTO>> GetAllAsync()
        {
            var sales = await _repository.GetAllAsync();
            return sales.Select(MapToDTO);
        }

        public async Task<SalesDTO> GetByIdAsync(int id)
        {
            var sale = await _repository.GetByIdAsync(id);
            if (sale == null) return null;
            return MapToDTO(sale);
        }

        public async Task CreateAsync(SalesDTO dto)
        {
            var sale = new Sale(dto.SaleDate, dto.TotalAmount, dto.PaymentMethod, dto.Status, dto.CustomerId);
            await _repository.AddAsync(sale);
        }

        public async Task UpdateAsync(SalesDTO dto)
        {
            var sale = await _repository.GetByIdAsync(dto.Id);
            if (sale == null) throw new Exception($"Sale with ID {dto.Id} not found.");
            sale.UpdateStatus(dto.Status);
            await _repository.UpdateAsync(sale);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        // ----- Mapper -----
        private static SalesDTO MapToDTO(Sale sale) => new SalesDTO
        {
            Id          = sale.Id,
            SaleDate    = sale.SaleDate,
            TotalAmount = sale.TotalAmount,
            PaymentMethod = sale.PaymentMethod,
            Status      = sale.Status,
            CustomerId  = sale.CustomerId
        };
    }
}