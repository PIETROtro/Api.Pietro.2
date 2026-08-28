using AtAPI.Data;
using AtAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AtAPI.Controllers;

public record RegistrarRequest(string Nome, string Email, string Senha, string ConfirmarSenha);
public record LoginRequest(string Email, string Senha);

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly BancoDbContext _db;
    private readonly SenhaService _senhaService;

    public AuthController(IConfiguration configuration, BancoDbContext db, SenhaService senhaService)
    {
        _configuration = configuration;
        _db = db;
        _senhaService = senhaService;
    }

    [AllowAnonymous]
    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar(RegistrarRequest input)
    {
        var nome = input.Nome?.Trim() ?? string.Empty;
        var email = input.Email?.Trim().ToLowerInvariant() ?? string.Empty;

        if (nome.Length < 3) return BadRequest(new { mensagem = "Informe um nome com pelo menos 3 caracteres." });
        if (!email.Contains('@') || email.Length < 5) return BadRequest(new { mensagem = "Informe um e-mail válido." });
        if (string.IsNullOrWhiteSpace(input.Senha) || input.Senha.Length < 6) return BadRequest(new { mensagem = "A senha deve ter pelo menos 6 caracteres." });
        if (input.Senha != input.ConfirmarSenha) return BadRequest(new { mensagem = "A confirmação da senha não confere." });
        if (await _db.Usuarios.AnyAsync(u => u.Email == email)) return Conflict(new { mensagem = "Já existe uma conta com esse e-mail." });

        var usuario = new Models.Usuario
        {
            Nome = nome,
            Email = email,
            SenhaHash = _senhaService.CriarHash(input.Senha)
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        return Ok(CriarToken(usuario));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest input)
    {
        var email = input.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

        if (usuario is null || !_senhaService.Verificar(input.Senha ?? string.Empty, usuario.SenhaHash))
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        return Ok(CriarToken(usuario));
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        id = User.FindFirstValue(ClaimTypes.NameIdentifier),
        nome = User.FindFirstValue(ClaimTypes.GivenName),
        email = User.FindFirstValue(ClaimTypes.Email),
        perfil = User.FindFirstValue(ClaimTypes.Role)
    });

    private object CriarToken(Models.Usuario usuario)
    {
        var keyText = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key não configurada em appsettings.json.");
        var issuer = _configuration["Jwt:Issuer"] ?? "AtAPI";
        var audience = _configuration["Jwt:Audience"] ?? "BancoSENAI";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyText));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(2);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Email),
            new Claim(ClaimTypes.GivenName, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, "Cliente")
        };

        var token = new JwtSecurityToken(issuer, audience, claims, expires: expires, signingCredentials: credentials);
        return new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            expiracao = expires,
            usuario = usuario.Nome,
            email = usuario.Email
        };
    }
}
