using Backend.DataAccess.Repository.IReponsitory;
using Backend.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public BlogController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var blogs = await _unitOfWork.Blog.GetAllAsync();
            return Ok(blogs);
        }

        [HttpPost]
        public async Task<IActionResult> Creat([FromBody] Blog blog)
        {
            await _unitOfWork.Blog.AddAsync(blog);
            await _unitOfWork.SaveAsync();
            return Ok(blog);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var blog = await _unitOfWork.Blog.GetAsync(u => u.Id == id);
            return Ok(blog);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Blog blog)
        {
            if (id != blog.Id)
                return BadRequest();

            var blogEdit = await _unitOfWork.Blog.GetAsync(u => u.Id == id);
            if (blogEdit == null)
                return NotFound();

            _unitOfWork.Blog.Update(blog);
            await _unitOfWork.SaveAsync();
            return Ok(blog);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var blogDel = await _unitOfWork.Blog.GetAsync(u => u.Id == id);

            if(blogDel == null)
                return BadRequest();

            _unitOfWork.Blog.Remove(blogDel);
            await _unitOfWork.SaveAsync();
            return Ok();
        }

        
    }
}
