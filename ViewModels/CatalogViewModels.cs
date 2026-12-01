using System.ComponentModel.DataAnnotations;

namespace HelpDeskIA2.ViewModels;

public sealed class CatalogViewModel
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
