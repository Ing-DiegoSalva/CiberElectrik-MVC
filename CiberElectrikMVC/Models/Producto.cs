using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("producto")]
    public class Producto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codpro")]
        [Display(Name = "Código")]
        public int CodPro { get; set; }

        [Required(ErrorMessage = "El campo nombre del producto es obligatorio")]
        [StringLength(80, ErrorMessage = "Máximo 80 caracteres")]
        [Column("nompro")]
        [Display(Name = "Nombre del producto")]
        public string NomPro { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo descripción es obligatorio")]
        [StringLength(300, ErrorMessage = "Máximo 300 caracteres")]
        [Column("despro")]
        [Display(Name = "Descripción")]
        public string DesPro { get; set; } = string.Empty;

        [Range(0.01, 999999.99, ErrorMessage = "El precio debe estar entre 0.01 y 999999.99")]
        [DataType(DataType.Currency)]
        [Column("prepro", TypeName = "money")]
        [Display(Name = "Precio")]
        public decimal PrePro { get; set; }

        [Range(0, 100000, ErrorMessage = "La cantidad debe estar entre 0 y 100000")]
        [Column("canpro")]
        [Display(Name = "Cantidad")]
        public int CanPro { get; set; }

        [Required(ErrorMessage = "El campo la fecha de ingreso es obligatorio")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Column("fecing", TypeName = "date")]
        [Display(Name = "Fecha de ingreso")]
        public DateTime FecIng { get; set; } = DateTime.Today;

        [Column("estpro")]
        [Display(Name = "Estado")]
        public bool EstPro { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione categoría")]
        [Column("codcat")]
        [Display(Name = "Categoría")]
        public int CodCat { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione marca")]
        [Column("codmar")]
        [Display(Name = "Marca")]
        public int CodMar { get; set; }

        [ForeignKey("CodCat")]
        [ValidateNever]
        public Categoria? Categoria { get; set; }

        [ForeignKey("CodMar")]
        [ValidateNever]
        public Marca? Marca { get; set; }
    }
}
