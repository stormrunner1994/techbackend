using Microsoft.AspNetCore.Mvc;
using Task1Backend.Dtos;
using Task1Backend.Repositories;
using Task1Backend.Services;

namespace Task1Backend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly IVerificationCodeStore _codeStore;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IUserRepository userRepo,
            IVerificationCodeStore codeStore,
            ILogger<AuthController> logger)
        {
            _userRepo = userRepo;
            _codeStore = codeStore;
            _logger = logger;
        }

        private static string NormalizeEmail(string email)
            => email.Trim().ToLowerInvariant();

        private static string Generate6DigitCode()
        {
            // 000000 - 999999
            var n = Random.Shared.Next(0, 1_000_000);
            return n.ToString("D6");
        }

        /// <summary>
        /// POST /register
        /// Body: { firstName, lastName, email }
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req, CancellationToken ct)
        {
            if (req is null ||
                string.IsNullOrWhiteSpace(req.FirstName) ||
                string.IsNullOrWhiteSpace(req.LastName) ||
                string.IsNullOrWhiteSpace(req.Email))
            {
                return BadRequest(new { message = "firstName, lastName, email are required" });
            }

            var email = NormalizeEmail(req.Email);

            try
            {
                var user = await _userRepo.CreateAsync(
                    firstName: req.FirstName.Trim(),
                    lastName: req.LastName.Trim(),
                    email: email,
                    ct: ct);

                return StatusCode(201, new
                {
                    id = user.Id,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    email = user.Email
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register failed");
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        /// <summary>
        /// POST /request
        /// Body: { email }
        /// - 6-digit code in RAM speichern
        /// - Code in Backend-Console loggen
        /// </summary>
        [HttpPost("request")]
        public IActionResult RequestCode([FromBody] RequestCodeRequest req)
        {
            if (req is null || string.IsNullOrWhiteSpace(req.Email))
                return BadRequest(new { message = "email is required" });

            var email = NormalizeEmail(req.Email);
            var code = Generate6DigitCode();

            var expiresAt = DateTimeOffset.UtcNow.AddMinutes(10);

            _codeStore.Set(email, code, expiresAt);

            return Ok(code);
        }

        /// <summary>
        /// POST /login
        /// Body: { email, code }
        /// - Code checken
        /// - 200 + user data, wenn ok
        /// - 401, wenn nicht ok
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
        {
            if (req is null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Code))
                return BadRequest(new { message = "email and code are required" });

            var email = NormalizeEmail(req.Email);
            var code = req.Code.Trim();

            if (!_codeStore.TryGet(email, out var record))
                return Unauthorized();

            if (DateTimeOffset.UtcNow > record.ExpiresAt)
            {
                _codeStore.Remove(email);
                return Unauthorized();
            }

            if (!string.Equals(record.Code, code, StringComparison.Ordinal))
                return Unauthorized();

            var user = await _userRepo.FindByEmailAsync(email, ct);
            if (user is null)
                return Unauthorized();
            _codeStore.Remove(email);

            var response = new LoginResponse(user.Id, user.FirstName, user.LastName);
            return Ok(response);
        }
    }

}
