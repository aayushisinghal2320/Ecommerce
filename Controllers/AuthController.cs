using Ecommerce.Data;
using Ecommerce.DTOs;
using Ecommerce.Model;
using Ecommerce.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EcommerceDbContext _DbContext;
        private readonly JwtService _jwtService;
        public AuthController(EcommerceDbContext context, JwtService jwtService)
        {
            _DbContext = context;
            _jwtService = jwtService;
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
            var ExistingUser = await _DbContext.Users.FirstOrDefaultAsync(u => u.UserEmail == dto.UserEmail);
            if (ExistingUser == null)
            {
                return BadRequest("User Already Exist");
            }



            var hashedpassword=BCrypt.Net.BCrypt.HashPassword(dto.Password);  //Used for Password Hashing  (Pass Encrpt form mae aata hai Db mae)

            var existingRole = await _DbContext.Roles.FirstOrDefaultAsync(role => role.RoleName == dto.Role);

            if (existingRole == null)
            {
                var userRole = new Role
                {
                    RoleName=dto.Role
                };
               await _DbContext.Roles.AddAsync(userRole);
                await _DbContext.SaveChangesAsync();
                existingRole = userRole;

            }
                //var ValidateRoleID = await _DbContext.Roles.Where(r => dto.RolesId.Contains(r.RoleId))
                //    .Select(r => r.RoleId)
                //    .ToListAsync();

                //if(ValidateRoleID.Count!=dto.RolesId.Count)
                //{
                //    return BadRequest("One of the Role Id is Invalid");
                //}

            User UserTocreat = new User
            {
                UserName=dto.UserName,
                UserEmail=dto.UserEmail,
                Password=hashedpassword,       
                UserRoles=new List<UserRole>
                {
                    new UserRole
                    {
                        RoleId=existingRole.RoleId
                    }
                }    
            };
           await _DbContext.Users.AddAsync(UserTocreat);
           await _DbContext.SaveChangesAsync();

            var token=_jwtService.GenerateToken(dto);   

            return Ok("User Login Successfully");
        }
    }
}
