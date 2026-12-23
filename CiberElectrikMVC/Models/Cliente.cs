using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("cliente")]
    public class Cliente
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codcli")]
        [Display(Name = "Código")]
        public int CodCli { get; set; }

        [Required(ErrorMessage = "El campo nombres es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Column("nomcli")]
        [Display(Name = "Nombres")]
        public string NomCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo apellido paterno es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Column("apepcli")]
        [Display(Name = "Apellido paterno")]
        public string ApePCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo apellido materno es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Column("apemcli")]
        [Display(Name = "Apellido materno")]
        public string ApeMCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo número de documento es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [Column("doccli")]
        [Display(Name = "Número de documento")]
        public string DocCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo fecha de nacimiento es obligatorio")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Column("feccli", TypeName = "date")]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FecCli { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "El campo nacionalidad es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("naccli")]
        [Display(Name = "Nacionalidad")]
        public string NacCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo dirección es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Column("dircli")]
        [Display(Name = "Dirección")]
        public string DirCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo teléfono es obligatorio")]
        [StringLength(7, ErrorMessage = "Máximo 7 caracteres")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Solo dígitos")]
        [Column("telcli")]
        [Display(Name = "Teléfono")]
        public string TelCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo celular es obligatorio")]
        [StringLength(9, ErrorMessage = "Máximo 9 caracteres")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Solo dígitos")]
        [Column("celcli")]
        [Display(Name = "Celular")]
        public string CelCli { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo correo es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [EmailAddress(ErrorMessage = "Correo no válido")]
        [Column("corcli")]
        [Display(Name = "Correo")]
        public string CorCli { get; set; } = string.Empty;

        [Column("estcli")]
        [Display(Name = "Estado")]
        public bool EstCli { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione distrito")]
        [Column("coddis")]
        [Display(Name = "Distrito")]
        public int CodDis { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione tipo de documento")]
        [Column("codtipd")]
        [Display(Name = "Tipo de documento")]
        public int CodTipD { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione sexo")]
        [Column("codsex")]
        [Display(Name = "Sexo")]
        public int CodSex { get; set; }

        [ForeignKey("CodDis")]
        [ValidateNever]
        public Distrito? Distrito { get; set; }

        [ForeignKey("CodTipD")]
        [ValidateNever]
        public TipoDocumento? TipoDocumento { get; set; }

        [ForeignKey("CodSex")]
        [ValidateNever]
        public Sexo? Sexo { get; set; }
    }
}
