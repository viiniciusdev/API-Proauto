using Microsoft.EntityFrameworkCore;
using API_Proauto.Data;
using API_Proauto.Models;

namespace API_Proauto.Services
{
    public class AssociadoService : IAssociadoService
    {
        private readonly AppDbContext _context;

        public AssociadoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Associado?> ObterPorIdAsync(int id)
        {
            return await _context.Associados.FindAsync(id);
        }

        public async Task<Associado?> AutenticarAsync(string cpf, string placa)
        {
            return await _context.Associados
                .FirstOrDefaultAsync(a => a.Cpf == cpf && a.Placa == placa);
        }

        public async Task<Associado?> AtualizarEnderecoAsync(int id, string novoEndereco)
        {
            var associado = await _context.Associados.FindAsync(id);

            if (associado is null)
            {
                return null;
            }

            associado.Endereco = novoEndereco;
            await _context.SaveChangesAsync();

            return associado;
        }
    }
}