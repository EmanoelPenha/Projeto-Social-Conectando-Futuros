using System.ComponentModel.DataAnnotations;

namespace COGNITA.ViewModels
{
    public class QuestaoFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Título é obrigatório")]
        [StringLength(100)]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "Conteúdo é obrigatório")]
        public string Conteudo { get; set; }

        [Required]
        public string Tags { get; set; }
    }
}
