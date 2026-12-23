namespace CiberElectrikMVC.Models
{
    // Opciones del menú (se usan en el menú lateral y en el menú principal)
    public static class MenuApp
    {
        public static readonly (string Controlador, string Titulo, string Descripcion, string Icono)[] Simples =
        {
            ("Categoria", "Categorías", "Clasificación de los productos", "🗂️"),
            ("Marca", "Marcas", "Marcas de los productos", "🏷️"),
            ("Distrito", "Distritos", "Distritos de residencia", "📍"),
            ("Rol", "Roles", "Roles de los empleados", "🛡️"),
            ("TipoDocumento", "Tipos de documento", "Documentos de identidad", "🆔"),
            ("Sexo", "Sexos", "Catálogo de sexo", "🚻"),
            ("EstadoCivil", "Estados civiles", "Catálogo de estado civil", "💍")
        };

        public static readonly (string Controlador, string Titulo, string Descripcion, string Icono)[] Cruzados =
        {
            ("Producto", "Productos", "Productos con su categoría y marca", "📦"),
            ("Empleado", "Empleados", "Personal con rol, distrito y datos de acceso", "👔"),
            ("Cliente", "Clientes", "Clientes con distrito, documento y sexo", "🤝")
        };
    }
}
