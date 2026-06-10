using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.API.Controllers;

[ApiController]
[Route("api/hotels")]
public class HotelsController : ControllerBase
{
    private readonly IHotelService _hotelService;
    public HotelsController(IHotelService hotelService) => _hotelService = hotelService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _hotelService.GetAllHotelsAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id) =>
        Ok(await _hotelService.GetHotelByIdAsync(id));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] HotelSearchDto filter) =>
        Ok(await _hotelService.SearchHotelsAsync(filter));

    [HttpGet("{id:guid}/rooms/available")]
    public async Task<IActionResult> GetAvailableRooms(
        Guid id,
        [FromQuery] DateTime checkIn,
        [FromQuery] DateTime checkOut,
        [FromQuery] int guests = 1) =>
        Ok(await _hotelService.GetAvailableRoomsAsync(id, checkIn, checkOut, guests));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateHotelDto dto)
    {
        var result = await _hotelService.CreateHotelAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.HotelId }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateHotelDto dto) =>
        Ok(await _hotelService.UpdateHotelAsync(id, dto));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _hotelService.DeleteHotelAsync(id);
        return NoContent();
    }

    [HttpPost("roomtypes")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddRoomType([FromBody] CreateRoomTypeDto dto) =>
        Ok(await _hotelService.AddRoomTypeAsync(dto));

    [HttpPost("amenities")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddAmenity([FromBody] CreateAmenityDto dto) =>
        Ok(await _hotelService.AddAmenityAsync(dto));
}
