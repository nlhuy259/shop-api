using Admin_Api.Models;
using Admin_Api.Services;
using Admin_Api.Dtos;
using Microsoft.AspNetCore.Mvc;
namespace Admin_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly InvoiceService _service;

    public InvoiceController(InvoiceService service)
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
        return Ok(ApiResponse<PagedResult<Invoice>>.SuccessResponse(result, "Invoices retrieved successfully"));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDetail(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Invoice ID", 400));

        var data = await _service.GetByIdAsync(id);
        if (data == null)
            return NotFound(ApiResponse.ErrorResponse("Invoice not found", 404));

        return Ok(ApiResponse<Invoice>.SuccessResponse(data, "Invoice retrieved successfully"));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Invoice data", 400));

        var Invoice = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetDetail), new { id = Invoice.Id },
            ApiResponse<Invoice>.SuccessResponse(Invoice, "Invoice created successfully", 201));
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (id < 1)
            return BadRequest(ApiResponse.ErrorResponse("Invalid Invoice ID", 400));

        var result = await _service.DeleteAsync(id);
        if (!result)
            return NotFound(ApiResponse.ErrorResponse("Invoice not found", 404));

        return Ok(ApiResponse.SuccessResponse("Invoice deleted successfully"));
    }
}