using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using API_Proauto.DTOs;
using API_Proauto.Services;

namespace API_Proauto.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/associados")]
    public class AssociadosController : ControllerBase
    {
        private readonly IAssociadoService _associadoService;

        public AssociadosController(IAssociadoService associadoService)
        {
            _associadoService = associadoService;
        }

        [HttpGet("me")]
        public async Task<ActionResult<AssociadoResponseDto>> ObterMeusDados()
        {
            var id = ObterIdDoToken();
            var associado = await _associadoService.ObterPorIdAsync(id);

            if (associado is null) return NotFound();

            return Ok(ParaDto(associado));
        }

        // atualizar dados do associado

        [HttpPut("me/endereco")]
        public async Task<ActionResult<AssociadoResponseDto>> AtualizarEndereco([FromBody] AtualizarEnderecoRequestDto request)
        {
            var id = ObterIdDoToken();
            var associado = await _associadoService.AtualizarEnderecoAsync(id, request.Endereco);

            if (associado is null) return NotFound();

            return Ok(ParaDto(associado));
        }

        private int ObterIdDoToken()  // Método para obter o ID do associado a partir do token JWT
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return int.Parse(claim);
        }


        private static AssociadoResponseDto ParaDto(Models.Associado a) => new()
        {
            Nome = a.Nome,
            Cpf = a.Cpf,
            Placa = a.Placa,
            Endereco = a.Endereco,
            Telefone = a.Telefone
        };
    }
}