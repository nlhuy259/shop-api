using Admin_Api.Models;
using Admin_Api.Services;
using Admin_Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Admin_Api.Controllers;

//[Authorize(Roles = "manager")]
[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _service;

    public ProductController(ProductService service)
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
        return Ok(ApiResponse<PagedResult<Product>>.SuccessResponse(result, "Products retrieved successfully"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid product ID", 400));

        var data = await _service.GetByIdAsync(id);
        if (data == null)
            return NotFound(ApiResponse.ErrorResponse("Product not found", 404));

        return Ok(ApiResponse<Product>.SuccessResponse(data, "Product retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid product data", 400));

        var product = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetDetail), new { id = product.Id },
            ApiResponse<Product>.SuccessResponse(product, "Product created successfully", 201));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid product ID", 400));

        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid product data", 400));

        var product = await _service.UpdateAsync(id, dto);
        if (product == null)
            return NotFound(ApiResponse.ErrorResponse("Product not found", 404));

        return Ok(ApiResponse<Product>.SuccessResponse(product, "Product updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid product ID", 400));

        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound(ApiResponse.ErrorResponse("Product not found", 404));

        return Ok(ApiResponse.SuccessResponse("Product deleted successfully"));
    }
}