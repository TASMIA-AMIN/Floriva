using Microsoft.AspNetCore.Mvc;using FlorivaBusinessLogic.Interfaces;using FlorivaBusinessLogic.DTO;
namespace FlorivaAPI.Controllers;
[ApiController][Route("api/[controller]")]public class ReviewsController(IProductService service):ControllerBase{
 [HttpGet]public async Task<IActionResult> Get()=>Ok(await service.GetReviewsAsync());[HttpGet("{id:int}")]public async Task<IActionResult> Get(int id){var x=(await service.GetReviewsAsync()).FirstOrDefault(r=>r.ReviewId==id);return x is null?NotFound():Ok(x);}[HttpPost]public async Task<IActionResult> Post(ReviewRequest r){try{var x=await service.AddReviewAsync(r);return CreatedAtAction(nameof(Get),new{id=x.ReviewId},x);}catch(InvalidOperationException e){return BadRequest(e.Message);}}
 [HttpPut("{id:int}")]public async Task<IActionResult> Put(int id,ReviewRequest r){try{return await service.UpdateReviewAsync(id,r)?NoContent():NotFound();}catch(InvalidOperationException e){return BadRequest(e.Message);}}
 [HttpDelete("{id:int}")]public async Task<IActionResult> Delete(int id)=>await service.DeleteReviewAsync(id)?NoContent():NotFound();}
