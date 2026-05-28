using HW2.Models;
using Microsoft.AspNetCore.Mvc;
using HW2.DAL;

namespace HW2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        [HttpPost("Register")]
        public IActionResult Register([FromBody] User newUser)
        {
            DBservices db = new DBservices();

            if (db.GetUserByEmail(newUser.Email1) != null)
            {
                return BadRequest();
            }

            newUser.Password1 = BCrypt.Net.BCrypt.HashPassword(newUser.Password1);
            int newId = db.InsertUser(newUser);

            if (newId > 0)
            {
                newUser.Id1 = newId;
                return Ok(newUser);
            }
            return BadRequest();
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            DBservices db = new DBservices();
            User user = db.GetUserByEmail(request.Email1);

            if (user != null && BCrypt.Net.BCrypt.Verify(request.Password1, user.Password1))
            {
                return Ok(user);
            }
            return NotFound();
        }

        [HttpPut("UpdateProfile/{id}")]
        public IActionResult UpdateProfile(int id, [FromBody] User updatedUser)
        {
            updatedUser.Password1 = BCrypt.Net.BCrypt.HashPassword(updatedUser.Password1);
            DBservices db = new DBservices();

            if (db.UpdateUserProfile(id, updatedUser.Name1, updatedUser.Password1))
            {
                return Ok(true);
            }
            return BadRequest();
        }

        [HttpGet("GetUserGames/{userId}")]
        public IActionResult GetUserGames(int userId)
        {
            DBservices db = new DBservices();
            return Ok(db.GetUserGames(userId));
        }
    }

    public class LoginRequest
    {
        public string Email1 { get; set; }
        public string Password1 { get; set; }
    }
}