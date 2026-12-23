using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("tipodocumento")]
    public class TipoDocumento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codtipd")]
        [Display(Name = "Código")]
        public int CodTipD { get; set; }

        [Required(ErrorMessage = "El campo nombre de tipo de documento es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nomtipd")]
        [Display(Name = "Nombre de tipo de documento")]
        public string NomTipD { get; set; } = string.Empty;

        [Column("esttipd")]
        [Display(Name = "Estado")]
        public bool EstTipD { get; set; } = true;
    }
}
