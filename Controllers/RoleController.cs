using Ecommerce.Data;
using Ecommerce.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly EcommerceDbContext _ecommerceDbContext;
        public RoleController(EcommerceDbContext ecommerceDbContext)
        {
            _ecommerceDbContext = ecommerceDbContext;
        }
        [HttpGet]   //this type of routing is known as attribute routing
        public ActionResult GetAll()
        {
            var Role = _ecommerceDbContext.Roles.ToList();
            return Ok(Role);
        }
        [HttpPost]
        public ActionResult Create([FromBody] Role role)
        {
            if(role== null)
            {
                return BadRequest();
            }
            Role roleUpdate=new Role { RoleName=role.RoleName,RoleId=role.RoleId};
            _ecommerceDbContext.Add(roleUpdate);
            _ecommerceDbContext.SaveChanges();
            return Ok("Insert Successfully");
        }
    }
}
