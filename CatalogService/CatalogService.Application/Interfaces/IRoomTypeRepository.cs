using CatalogService.Domain.Entities;

namespace CatalogService.Application.Interfaces;

public interface IRoomTypeRepository
{
    Task<IEnumerable<RoomType>> GetByHotelIdAsync(Guid hotelId);
    Task<RoomType?> GetByIdAsync(Guid roomTypeId);
    Task AddAsync(RoomType roomType);
    Task UpdateAsync(RoomType roomType);
    Task DeleteAsync(Guid roomTypeId);
}
