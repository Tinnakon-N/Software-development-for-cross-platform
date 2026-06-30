using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _service;

        public UsersController(IUserService service)
        {
            _service = service;
        }

        // GET: api/users
        [HttpGet]
        public ActionResult<IEnumerable<USER>> GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/users/5
        [HttpGet("{id}")]
        public ActionResult<USER> GetById(int id)
        {
            var user = _service.GetById(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<USER> Create(USER user)
        {
            var created = _service.Create(user);
            // 🛠️ แก้ไขตรงนี้: แมตช์พารามิเตอร์เป็น 'id' ตัวเล็ก เพื่อป้องกันการเกิด Error 404 ใน Swagger
            return CreatedAtAction(nameof(GetById), new { id = created.UserId }, created);
        }

        // PUT: api/users/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, USER user)
        {
            var success = _service.Update(id, user);
            if (!success) return NotFound();
            return NoContent();
        }

        // DELETE: api/users/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _service.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}