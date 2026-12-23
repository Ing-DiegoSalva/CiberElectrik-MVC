using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("categoria")]
    public class Categoria
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codcat")]
        [Display(Name = "Código")]
        public int CodCat { get; set; }

        [Required(ErrorMessage = "El campo nombre de categoría es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nomcat")]
        [Display(Name = "Nombre de categoría")]
        public string NomCat { get; set; } = string.Empty;

        [Column("estcat")]
        [Display(Name = "Estado")]
        public bool EstCat { get; set; } = true;
    }
}
