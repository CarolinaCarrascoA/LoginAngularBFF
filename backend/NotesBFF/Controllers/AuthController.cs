using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotesBFF.DTOs;
using NotesBFF.Models;
using NotesBFF.Services;

namespace NotesBFF.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtService jwtService,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtService = jwtService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            try
            {
                _logger.LogInformation("Intento de registro para email: {Email}", model.Email);
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .SelectMany(x => x.Value?.Errors.Select(e => e.ErrorMessage) ?? new List<string>());
                    _logger.LogWarning("ModelState inválido: {Errors}", string.Join(", ", errors));
                    return BadRequest(new { message = "Datos inválidos", errors = errors });
                }

                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    _logger.LogWarning("Usuario ya existe: {Email}", model.Email);
                    return BadRequest(new { message = "El usuario ya existe" });
                }

                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (!result.Succeeded)
                {
                    _logger.LogWarning("Error al crear usuario {Email}: {Errors}", 
                        model.Email, 
                        string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}"))
                    );
                    return BadRequest(new { 
                        message = "Error al crear usuario", 
                        errors = result.Errors.Select(e => new { code = e.Code, description = e.Description }) 
                    });
                }

                var token = _jwtService.GenerateToken(user);

                _logger.LogInformation("Usuario registrado: {Email}", model.Email);

                return Ok(new AuthResponseDto
                {
                    Token = token,
                    Email = user.Email ?? "",
                    FirstName = user.FirstName ?? "",
                    LastName = user.LastName ?? "",
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante el registro");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    return Unauthorized(new { message = "Credenciales inválidas" });
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
                if (!result.Succeeded)
                {
                    return Unauthorized(new { message = "Credenciales inválidas" });
                }

                var token = _jwtService.GenerateToken(user);

                _logger.LogInformation("Usuario logueado: {Email}", model.Email);

                return Ok(new AuthResponseDto
                {
                    Token = token,
                    Email = user.Email ?? "",
                    FirstName = user.FirstName ?? "",
                    LastName = user.LastName ?? "",
                    ExpiresAt = DateTime.UtcNow.AddDays(7)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error durante el login");
                return StatusCode(500, new { message = "Error interno del servidor" });
            }
        }

        [HttpPost("refresh")]
        public IActionResult RefreshToken([FromBody] string token)
        {
            try
            {
                var principal = _jwtService.ValidateToken(token);
                if (principal == null)
                {
                    return Unauthorized(new { message = "Token inválido" });
                }

                // Aquí podrías implementar lógica adicional para refresh tokens
                // Por simplicidad, validamos y devolvemos el mismo token si es válido

                return Ok(new { message = "Token válido" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar token");
                return Unauthorized(new { message = "Token inválido" });
            }
        }
    }
}