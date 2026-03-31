using Admin_Api.Models;
using Admin_Api.Services;
using Admin_Api.Dtos;
using Microsoft.AspNetCore.Mvc;
namespace Admin_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly CategoryService _service;

    public CategoryController(CategoryService service)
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
        return Ok(ApiResponse<PagedResult<Category>>.SuccessResponse(result, "Categories retrieved successfully"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Category ID", 400));

        var data = await _service.GetByIdAsync(id);
        if (data == null)
            return NotFound(ApiResponse.ErrorResponse("Category not found", 404));

        return Ok(ApiResponse<Category>.SuccessResponse(data, "Category retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Category data", 400));

        var Category = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetDetail), new { id = Category.Id },
            ApiResponse<Category>.SuccessResponse(Category, "Category created successfully", 201));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Category ID", 400));

        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Category data", 400));

        var Category = await _service.UpdateAsync(id, dto);
        if (Category == null)
            return NotFound(ApiResponse.ErrorResponse("Category not found", 404));

        return Ok(ApiResponse<Category>.SuccessResponse(Category, "Category updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Category ID", 400));

        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound(ApiResponse.ErrorResponse("Category not found", 404));

        return Ok(ApiResponse.SuccessResponse("Category deleted successfully"));
    }
}