using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Review_7_Web_API.Data;

namespace Review_7_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PoliciesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public PoliciesController(ApplicationDbContext context)
        {
            this._context = context;
        }
        [HttpGet]
        public IActionResult GetPolicies()
        {
            return Ok(_context.Policies.ToList());
        }
    }
}
