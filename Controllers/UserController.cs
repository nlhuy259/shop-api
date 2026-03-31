using Admin_Api.Models;
using Admin_Api.Services;
using Admin_Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly UserService _service;

    public UserController(UserService service)
    {
        _service = service;
    }

    // GET: api/user?page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationDto dto)
    {
        if (dto.Page < 1) dto.Page = 1;
        if (dto.PageSize < 1) dto.PageSize = 5;
        if (dto.PageSize > 100) dto.PageSize = 100;

        var result = await _service.GetAllAsync(dto);

        return Ok(ApiResponse<PagedResult<User>>
            .SuccessResponse(result, "Users retrieved successfully"));
    }

    // GET: api/user/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid User ID", 400));

        var data = await _service.GetByIdAsync(id);

        if (data == null)
            return NotFound(ApiResponse.ErrorResponse("User not found", 404));

        return Ok(ApiResponse<User>
            .SuccessResponse(data, "User retrieved successfully"));
    }

    // DELETE: api/user/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid User ID", 400));

        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound(ApiResponse.ErrorResponse("User not found", 404));

        return Ok(ApiResponse
            .SuccessResponse("User deleted successfully"));
    }
}