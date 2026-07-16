using Microsoft.EntityFrameworkCore;
using API_Proauto.Data;
using API_Proauto.Models;
using API_Proauto.Services;
using Xunit;

namespace Test_API_Proauto
{
    public class TesteAssociados
    {
        private static AppDbContext CriarContextoComDados()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);

            context.Associados.Add(new Associado
            {
                Id = 1,
                Nome = "Katleen",
                Cpf = "14000552835",
                Placa = "CDT456",
                Endereco = "Rua Antiga, 10",
                Telefone = "31 971140529"
            });

            context.SaveChanges();
            return context;
        }

        [Fact]
        public async Task AutenticarAsync_ComDadosCorretos_DeveRetornarAssociado()
        {
            var context = CriarContextoComDados();
            var service = new AssociadoService(context);

            var resultado = await service.AutenticarAsync("14000552835", "CDT456");

            Assert.NotNull(resultado);
            Assert.Equal("Katleen", resultado!.Nome);
        }

        [Fact]
        public async Task AutenticarAsync_ComDadosErrados_DeveRetornarNulo()
        {
            var context = CriarContextoComDados();
            var service = new AssociadoService(context);

            var resultado = await service.AutenticarAsync("00000000000", "ZZZ0000");

            Assert.Null(resultado);
        }

        [Fact]
        public async Task AtualizarEnderecoAsync_DeveAtualizarSomenteEndereco()
        {
            var context = CriarContextoComDados();
            var service = new AssociadoService(context);

            var resultado = await service.AtualizarEnderecoAsync(1, "Rua Nova, 500");

            Assert.NotNull(resultado);
            Assert.Equal("Rua Nova, 500", resultado!.Endereco);
            Assert.Equal("Katleen", resultado.Nome);
        }
    }
}