using Admin_Api.Models;
using Admin_Api.Services;
using Admin_Api.Dtos;
using Microsoft.AspNetCore.Mvc;
namespace Admin_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly InventoryService _service;

    public InventoryController(InventoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDto dto)
    {
        if (dto.Page < 1) dto.Page = 1;
        if (dto.PageSize < 1) dto.PageSize = 5;
        if (dto.PageSize > 100) dto.PageSize = 100;

        var result = await _service.GetAllAsync(dto);
        return Ok(ApiResponse<PagedResult<Inventory>>.SuccessResponse(result, "Inventory items retrieved successfully"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Inventory ID", 400));

        var data = await _service.GetByIdAsync(id);
        if (data == null)
            return NotFound(ApiResponse.ErrorResponse("Inventory not found", 404));

        return Ok(ApiResponse<Inventory>.SuccessResponse(data, "Inventory retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInventoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Inventory data", 400));

        var Inventory = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetDetail), new { id = Inventory.Id },
            ApiResponse<Inventory>.SuccessResponse(Inventory, "Inventory created successfully", 201));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Inventory ID", 400));

        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound(ApiResponse.ErrorResponse("Inventory not found", 404));

        return Ok(ApiResponse.SuccessResponse("Inventory deleted successfully"));
    }
}