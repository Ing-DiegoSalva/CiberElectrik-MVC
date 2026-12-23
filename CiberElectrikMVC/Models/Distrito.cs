using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("distrito")]
    public class Distrito
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("coddis")]
        [Display(Name = "Código")]
        public int CodDis { get; set; }

        [Required(ErrorMessage = "El campo nombre de distrito es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nomdis")]
        [Display(Name = "Nombre de distrito")]
        public string NomDis { get; set; } = string.Empty;

        [Column("estdis")]
        [Display(Name = "Estado")]
        public bool EstDis { get; set; } = true;
    }
}
