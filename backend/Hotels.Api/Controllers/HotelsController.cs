using Hotels.Application.DTOs;
using Hotels.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace Hotels.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController(IHotelService hotelService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<HotelDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<HotelDto>>> GetAll([FromQuery] string? name, [FromQuery, Range(1, 5)] int? rating, CancellationToken cancellationToken)
    {
        var hotels = await hotelService.GetAllAsync(name, rating, cancellationToken);
        return Ok(hotels);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<HotelDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HotelDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var hotel = await hotelService.GetByIdAsync(id, cancellationToken);
        if (hotel is null)
        {
            return NotFound();
        }

        return Ok(hotel);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType<HotelDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<HotelDto>> Create(CreateHotelRequest request, CancellationToken cancellationToken)
    {
        var hotel = await hotelService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = hotel.Id }, hotel);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HotelDto>> Update(int id, UpdateHotelRequest request, CancellationToken cancellationToken)
    {
        var hotelUpdate = await hotelService.UpdateAsync(id, request, cancellationToken);
        return hotelUpdate ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var hotelDelete = await hotelService.DeleteAsync(id, cancellationToken);
        return hotelDelete ? NoContent() : NotFound();
    }
}
