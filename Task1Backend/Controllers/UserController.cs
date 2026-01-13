using Microsoft.AspNetCore.Mvc;
using Task1Backend.Dtos;
using Task1Backend.Models;
using Task1Backend.Storage;

namespace Task1Backend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private static readonly string[] FirstNames = { "Max", "Anna", "John", "Emily", "Tom" };
        private static readonly string[] LastNames = { "Smith", "Miller", "Brown", "Taylor", "Wilson" };
        private static readonly Random _random = new();


        // GET /users
        [HttpGet]
        public ActionResult<List<UserDto>> GetUsers()
        {
            return Ok(UserStorage.GetAll().Select(u => new UserDto()
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email
            }).ToList());
        }

        // POST /users/random
        [HttpPost("random")]
        public ActionResult<UserDto> CreateRandomUser()
        {
            var firstName = FirstNames[_random.Next(FirstNames.Length)];
            var lastName = LastNames[_random.Next(LastNames.Length)];

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = firstName.ToLower() + "." + lastName.ToLower() + "@gmail.com"
            };

            var createdUser = UserStorage.Add(user);
            var createdUserDto = new UserDto()
            {
                Id = createdUser.Id,
                FirstName = createdUser.FirstName,
                LastName = createdUser.LastName,
                Email = createdUser.Email
            };

            return Created($"/users/{createdUserDto.Id}", createdUserDto);
        }
    }
}
