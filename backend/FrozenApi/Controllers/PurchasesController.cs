/*
Purpose: Purchases controller for supplier purchase management
Author: AI Assistant
Date: 2024
*/
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FrozenApi.Services;
using FrozenApi.Models;
using FrozenApi.Data;
using Microsoft.EntityFrameworkCore;

namespace FrozenApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;
        private readonly AppDbContext _context;

        public PurchasesController(IPurchaseService purchaseService, AppDbContext context)
        {
            _purchaseService = purchaseService;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResponse<PurchaseDto>>>> GetPurchases(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _purchaseService.GetPurchasesAsync(page, pageSize);
                return Ok(new ApiResponse<PagedResponse<PurchaseDto>>
                {
                    Success = true,
                    Message = "Purchases retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<PagedResponse<PurchaseDto>>
                {
                    Success = false,
                    Message = "An error occurred",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<PurchaseDto>>> GetPurchase(int id)
        {
            try
            {
                var result = await _purchaseService.GetPurchaseByIdAsync(id);
                if (result == null)
                {
                    return NotFound(new ApiResponse<PurchaseDto>
                    {
                        Success = false,
                        Message = "Purchase not found"
                    });
                }

                return Ok(new ApiResponse<PurchaseDto>
                {
                    Success = true,
                    Message = "Purchase retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<PurchaseDto>
                {
                    Success = false,
                    Message = "An error occurred",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<PurchaseDto>>> CreatePurchase([FromBody] CreatePurchaseRequest request)
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized(new ApiResponse<PurchaseDto>
                    {
                        Success = false,
                        Message = "Invalid user"
                    });
                }

                var result = await _purchaseService.CreatePurchaseAsync(request, userId);
                return CreatedAtAction(nameof(GetPurchase), new { id = result.Id }, new ApiResponse<PurchaseDto>
                {
                    Success = true,
                    Message = "Purchase created successfully",
                    Data = result
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new ApiResponse<PurchaseDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Errors = new List<string> { ex.Message }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<PurchaseDto>
                {
                    Success = false,
                    Message = "An error occurred",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpPost("{id}/upload")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<ActionResult<ApiResponse<string>>> UploadInvoice(int id, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "No file uploaded"
                    });
                }

                var purchase = await _purchaseService.GetPurchaseByIdAsync(id);
                if (purchase == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Purchase not found"
                    });
                }

                // Validate file type
                var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Invalid file type. Allowed: PDF, JPG, PNG"
                    });
                }

                // Create uploads directory if it doesn't exist
                var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "storage", "purchases");
                if (!Directory.Exists(uploadsDir))
                {
                    Directory.CreateDirectory(uploadsDir);
                }

                // Generate unique filename
                var fileName = $"{id}_{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsDir, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Update purchase record
                var purchaseEntity = await _context.Purchases.FindAsync(id);
                if (purchaseEntity != null)
                {
                    purchaseEntity.InvoiceFileName = file.FileName;
                    purchaseEntity.InvoiceFilePath = $"storage/purchases/{fileName}";
                    await _context.SaveChangesAsync();
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Invoice uploaded successfully",
                    Data = fileName
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "An error occurred",
                    Errors = new List<string> { ex.Message }
                });
            }
        }

        [HttpGet("{id}/invoice")]
        [Authorize]
        public async Task<IActionResult> DownloadInvoice(int id)
        {
            try
            {
                var purchase = await _purchaseService.GetPurchaseByIdAsync(id);
                if (purchase == null)
                {
                    return NotFound();
                }

                var purchaseEntity = await _context.Purchases.FindAsync(id);
                if (purchaseEntity == null || string.IsNullOrEmpty(purchaseEntity.InvoiceFilePath))
                {
                    return NotFound();
                }

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), purchaseEntity.InvoiceFilePath);
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound();
                }

                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                var contentType = purchaseEntity.InvoiceFileName?.EndsWith(".pdf") == true 
                    ? "application/pdf" 
                    : "image/jpeg";

                return File(fileBytes, contentType, purchaseEntity.InvoiceFileName ?? "invoice");
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
    }
}

