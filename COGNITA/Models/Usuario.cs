namespace COGNITA.Models
{
    public class Usuario
    {
        public string Id { get; set; } = string.Empty;   // Guid

        public string Nome { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string SenhaHash { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
    }
}
