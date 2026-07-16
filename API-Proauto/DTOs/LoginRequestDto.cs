namespace API_Proauto.DTOs
{
    public class LoginRequestDto
    {
        public string Cpf { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
    }
}
