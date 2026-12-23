using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("sexo")]
    public class Sexo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codsex")]
        [Display(Name = "Código")]
        public int CodSex { get; set; }

        [Required(ErrorMessage = "El campo nombre de sexo es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nomsex")]
        [Display(Name = "Nombre de sexo")]
        public string NomSex { get; set; } = string.Empty;

        [Column("estsex")]
        [Display(Name = "Estado")]
        public bool EstSex { get; set; } = true;
    }
}
