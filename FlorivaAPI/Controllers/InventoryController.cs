using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;using FlorivaDataAccess.Data;using FlorivaBusinessLogic.Interfaces;using FlorivaBusinessLogic.DTO;
namespace FlorivaAPI.Controllers;
[ApiController][Route("api/[controller]")]public class InventoryController(FlorivaDbContext db,IProductService service):ControllerBase{
 [HttpGet]public async Task<IActionResult> Get()=>Ok(await db.Inventories.Include(x=>x.Product).OrderBy(x=>x.AvailableQuantity).ToListAsync());
 [HttpGet("low-stock")]public async Task<IActionResult> Low()=>Ok(await db.Inventories.Include(x=>x.Product).Where(x=>x.AvailableQuantity<=x.LowStockThreshold).ToListAsync());
 [HttpPost("{productId:int}/transactions")]public async Task<IActionResult> Adjust(int productId,InventoryAdjustRequest r){try{return Ok(await service.AdjustStockAsync(productId,r));}catch(KeyNotFoundException e){return NotFound(e.Message);}catch(InvalidOperationException e){return BadRequest(e.Message);}}
 [HttpGet("transactions")]public async Task<IActionResult> Transactions()=>Ok(await db.StockTransactions.Include(x=>x.Product).OrderByDescending(x=>x.TransactionDate).ToListAsync());
 [HttpPut("{productId:int}/threshold/{threshold:int}")]public async Task<IActionResult> Threshold(int productId,int threshold){if(threshold<0)return BadRequest("Threshold cannot be negative.");var x=await db.Inventories.SingleOrDefaultAsync(i=>i.ProductId==productId);if(x is null)return NotFound();x.LowStockThreshold=threshold;x.LastUpdated=DateTime.UtcNow;await db.SaveChangesAsync();return NoContent();}}
