using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CiberElectrikMVC.Models
{
    [Table("empleado")]
    public class Empleado
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("codemp")]
        [Display(Name = "Código")]
        public int CodEmp { get; set; }

        [Required(ErrorMessage = "El campo nombres es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Column("nomemp")]
        [Display(Name = "Nombres")]
        public string NomEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo apellido paterno es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Column("apepemp")]
        [Display(Name = "Apellido paterno")]
        public string ApePEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo apellido materno es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [Column("apememp")]
        [Display(Name = "Apellido materno")]
        public string ApeMEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo número de documento es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [Column("docemp")]
        [Display(Name = "Número de documento")]
        public string DocEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo dirección es obligatorio")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres")]
        [Column("diremp")]
        [Display(Name = "Dirección")]
        public string DirEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo fecha de nacimiento es obligatorio")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Column("fecemp", TypeName = "date")]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime FecEmp { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "El campo nacionalidad es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("nacemp")]
        [Display(Name = "Nacionalidad")]
        public string NacEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo teléfono es obligatorio")]
        [StringLength(15, ErrorMessage = "Máximo 15 caracteres")]
        [Column("telemp")]
        [Display(Name = "Teléfono")]
        public string TelEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo celular es obligatorio")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        [Column("celemp")]
        [Display(Name = "Celular")]
        public string CelEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo correo es obligatorio")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres")]
        [EmailAddress(ErrorMessage = "Correo no válido")]
        [Column("coremp")]
        [Display(Name = "Correo")]
        public string CorEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo usuario es obligatorio")]
        [StringLength(40, ErrorMessage = "Máximo 40 caracteres")]
        [Column("usuemp")]
        [Display(Name = "Usuario")]
        public string UsuEmp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo clave es obligatorio")]
        [StringLength(250, ErrorMessage = "Máximo 250 caracteres")]
        [DataType(DataType.Password)]
        [Column("claemp")]
        [Display(Name = "Clave")]
        public string ClaEmp { get; set; } = string.Empty;

        [Column("estemp")]
        [Display(Name = "Estado")]
        public bool EstEmp { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione distrito")]
        [Column("coddis")]
        [Display(Name = "Distrito")]
        public int CodDis { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione rol")]
        [Column("codrol")]
        [Display(Name = "Rol")]
        public int CodRol { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione tipo de documento")]
        [Column("codtipd")]
        [Display(Name = "Tipo de documento")]
        public int CodTipD { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione sexo")]
        [Column("codsex")]
        [Display(Name = "Sexo")]
        public int CodSex { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione estado civil")]
        [Column("codestc")]
        [Display(Name = "Estado civil")]
        public int CodEstC { get; set; }

        [ForeignKey("CodDis")]
        [ValidateNever]
        public Distrito? Distrito { get; set; }

        [ForeignKey("CodRol")]
        [ValidateNever]
        public Rol? Rol { get; set; }

        [ForeignKey("CodTipD")]
        [ValidateNever]
        public TipoDocumento? TipoDocumento { get; set; }

        [ForeignKey("CodSex")]
        [ValidateNever]
        public Sexo? Sexo { get; set; }

        [ForeignKey("CodEstC")]
        [ValidateNever]
        public EstadoCivil? EstadoCivil { get; set; }
    }
}
