using System.ComponentModel.DataAnnotations;

namespace TodoApp.Models;

// Një detyrë në listë. EF Core e kthen këtë klasë në tabelën "Todos".
public class TodoItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titulli është i detyrueshëm")]
    [StringLength(100, ErrorMessage = "Titulli mund të ketë maksimumi 100 shkronja")]
    public string Title { get; set; } = "";

    [StringLength(500, ErrorMessage = "Shënimet mund të kenë maksimumi 500 shkronja")]
    public string? Notes { get; set; }

    public bool IsDone { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
