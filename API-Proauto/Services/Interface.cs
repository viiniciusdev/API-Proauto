using API_Proauto.Models;

namespace API_Proauto.Services
{
    public interface IAssociadoService
    {
        Task<Associado?> AutenticarAsync(string cpf, string placa);
        Task<Associado?> ObterPorIdAsync(int id);
        Task<Associado?> AtualizarEnderecoAsync(int id, string novoEndereco);
    }
}