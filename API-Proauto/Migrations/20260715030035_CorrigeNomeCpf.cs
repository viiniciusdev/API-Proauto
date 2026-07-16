using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API_Proauto.Migrations
{
    /// <inheritdoc />
    public partial class CorrigeNomeCpf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "cpf",
                table: "Associados",
                newName: "Cpf");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Cpf",
                table: "Associados",
                newName: "cpf");
        }
    }
}
