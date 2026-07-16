using Microsoft.AspNetCore.Mvc;
using API_Proauto.DTOs;
using API_Proauto.Services;

namespace API_Proauto.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAssociadoService _associadoService;
        private readonly TokenService _tokenService;

        public AuthController(IAssociadoService associadoService, TokenService tokenService)
        {
            _associadoService = associadoService;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            var associado = await _associadoService.AutenticarAsync(request.Cpf, request.Placa);

            if (associado is null)
            {
                return Unauthorized(new { mensagem = "CPF ou placa inválidos." });
            }

            var token = _tokenService.GerarToken(associado);

            return Ok(new LoginResponseDto { Token = token });
        }
    }
}