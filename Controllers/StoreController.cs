using Admin_Api.Models;
using Admin_Api.Services;
using Admin_Api.Dtos;
using Microsoft.AspNetCore.Mvc;
namespace Admin_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StoreController : ControllerBase
{
    private readonly StoreService _service;

    public StoreController(StoreService service)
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
        return Ok(ApiResponse<PagedResult<Store>>.SuccessResponse(result, "Stores retrieved successfully"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Store ID", 400));

        var data = await _service.GetByIdAsync(id);
        if (data == null)
            return NotFound(ApiResponse.ErrorResponse("Store not found", 404));

        return Ok(ApiResponse<Store>.SuccessResponse(data, "Store retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStoreDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Store data", 400));

        var Store = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetDetail), new { id = Store.Id },
            ApiResponse<Store>.SuccessResponse(Store, "Store created successfully", 201));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateStoreDto dto)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Store ID", 400));

        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Store data", 400));

        var Store = await _service.UpdateAsync(id, dto);
        if (Store == null)
            return NotFound(ApiResponse.ErrorResponse("Store not found", 404));

        return Ok(ApiResponse<Store>.SuccessResponse(Store, "Store updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Store ID", 400));

        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound(ApiResponse.ErrorResponse("Store not found", 404));

        return Ok(ApiResponse.SuccessResponse("Store deleted successfully"));
    }
}