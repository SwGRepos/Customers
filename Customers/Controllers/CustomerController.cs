using Customers.Data;
using Customers.Data.Models;
using Customers.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Customers.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {

        private readonly DbContextClass _context;
        public CustomerController(DbContextClass context)
        {
            _context = context;
        }
        [Route("GetRequestsById")]
        [HttpGet]
        public IActionResult GetMyRequests(int Id)
        {
            var value = _context.Request.Where(x => x.RequestedBy == Id).OrderBy(x => x.CreatedDate).ToList();
            return new OkObjectResult(value);
        }
        [Route("GetAllDepartments")]
        [HttpGet]
        public IActionResult GetAllDepartments()
        {
            var value = _context.Department.ToList();
            return new OkObjectResult(value);
        }

        [Route("NewRequest")]
        [HttpPost]
        public IActionResult CreateRequest([FromBody] RequestB request)
        {
            if(request == null)
                throw new ArgumentNullException(nameof(request));
            var value = _context.Request.Add((Request)request);
            return new OkObjectResult(value);
        }

    }
}

