using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("marca")]
    public class Marca
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codmar")]
        [Display(Name = "Código")]
        public int CodMar { get; set; }

        [Required(ErrorMessage = "El campo nombre de marca es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nommar")]
        [Display(Name = "Nombre de marca")]
        public string NomMar { get; set; } = string.Empty;

        [Column("estmar")]
        [Display(Name = "Estado")]
        public bool EstMar { get; set; } = true;
    }
}
