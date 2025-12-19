namespace COGNITA.Models
{
    public class Questao
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Conteudo { get; set; } = string.Empty;

        public string Autor { get; set; } = string.Empty;

        // FK textual do usuário no sistema
        public string AutorId { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Nunca null
        public List<string> Tags { get; set; } = new List<string>();
    }
}
