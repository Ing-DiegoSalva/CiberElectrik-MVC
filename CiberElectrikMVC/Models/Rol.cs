using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("rol")]
    public class Rol
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codrol")]
        [Display(Name = "Código")]
        public int CodRol { get; set; }

        [Required(ErrorMessage = "El campo nombre de rol es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nomrol")]
        [Display(Name = "Nombre de rol")]
        public string NomRol { get; set; } = string.Empty;

        [Column("estrol")]
        [Display(Name = "Estado")]
        public bool EstRol { get; set; } = true;
    }
}
