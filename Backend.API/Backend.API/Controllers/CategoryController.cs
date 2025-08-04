using Backend.DataAccess.Repository.IReponsitory;
using Backend.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _unitOfWork.Category.GetAllAsync();
            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var category = await _unitOfWork.Category.GetAsync(u => u.Id == id);
            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Creat(Category category)
        {
            await _unitOfWork.Category.AddAsync(category);
            await _unitOfWork.SaveAsync();
            return Ok(category);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var categoryDel = await _unitOfWork.Category.GetAsync(u => u.Id == id);
            if (categoryDel == null)
                return NotFound();

            _unitOfWork.Category.Remove(categoryDel);
            await _unitOfWork.SaveAsync();
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Category category)
        {
            if( id != category.Id )
                return BadRequest();

            var categoryEdit = await _unitOfWork.Category.GetAsync(u => u.Id == id);
            if (categoryEdit == null)
                return NotFound();

            _unitOfWork.Category.Update(category);
            await _unitOfWork.SaveAsync();
            return Ok(category);
        }

        
    }
}
