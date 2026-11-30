using Ecommerce.Data;
using Ecommerce.DTOs;
using Ecommerce.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EcommerceDbContext _DbContext;
        public AuthController(EcommerceDbContext context)
        {
            context = _DbContext;
        }

        [HttpPost]
        public ActionResult Login()
        {
            return Ok("Login");
        }
        [HttpPost]
        public async Task<ActionResult> Register([FromBody] RegistrationRequestDTOs dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (dto == null)
            {
                return BadRequest("Dto is Invalid");
            }
            var hashedpassword=BCrypt.Net.BCrypt.HashPassword(dto.Password);  //Used for Password Hashing  (Pass Encrpt form mae aata hai Db mae)

            var ValidateRoleID = await _DbContext.Roles.Where(r => dto.RolesId.Contains(r.RoleId))
                .Select(r => r.RoleId)
                .ToListAsync();

            if(ValidateRoleID.Count!=dto.RolesId.Count)
            {
                return BadRequest("One of the Role Id is Invalid");
            }

            User UserTocreat = new User
            {
                UserName=dto.UserName,
                UserEmail=dto.UserEmail,
                Password=hashedpassword,
                UserRoles=dto.RolesId.Select(RoleId=>new UserRole {RoleId=RoleId}).ToList(),
            };
           await _DbContext.Users.AddAsync(UserTocreat);
           await _DbContext.SaveChangesAsync();

            return Ok("User Login Successfully");
        }
    }
}
