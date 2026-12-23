using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("estadocivil")]
    public class EstadoCivil
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codestc")]
        [Display(Name = "Código")]
        public int CodEstC { get; set; }

        [Required(ErrorMessage = "El campo nombre de estado civil es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nomestc")]
        [Display(Name = "Nombre de estado civil")]
        public string NomEstC { get; set; } = string.Empty;

        [Column("estestc")]
        [Display(Name = "Estado")]
        public bool EstEstC { get; set; } = true;
    }
}
