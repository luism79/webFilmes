using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebFilmes.Model
{
    public class Filme
    {
        [Key]
        [Column(TypeName = "integer")]
        public int Id { get; set; }
        
        [Column(TypeName = "varchar(100)")]
        [Display(Name = "Título")]
        [Required(ErrorMessage = "É necessário informar o título.")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Data Lançamento")]
        public DateOnly? DataLancamento { get; set; }

        [Column(TypeName = "varchar(50)")]
        [Display(Name = "Gênero")]
        [Required(ErrorMessage = "É necessário informar o gênero.")]
        [StringLength(50)]
        public string Genero { get; set; } = string.Empty;
        
        [Column(TypeName = "numeric(10,2)")]
        [Display(Name = "Preço")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "É necessário informar o preço.")]
        public decimal Preco {  get; set; } = decimal.Zero;

        [Column(TypeName = "integer")]
        [Display(Name = "Avaliação")]
        [Range(0, 10, ErrorMessage = "A Avaliação deve ter um valor entre 0 e 10.")]
        [Required(ErrorMessage = "É necessário informar uma avaliação.")]
        public int Avaliacao { get; set; } = 0;
    }
}
