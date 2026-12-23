namespace CiberElectrikMVC.Models
{
    public interface IPaginado
    {
        int PageIndex { get; }
        int TotalPages { get; }
        int TotalItems { get; }
        bool HasPreviousPage { get; }
        bool HasNextPage { get; }
    }
}
