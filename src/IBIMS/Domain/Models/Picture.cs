using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace IBIMS.Domain;

[Table("picture")]
public class Picture
{
    [Key]
    [Column(Order = 1, TypeName = "serial")]
    public int Id { get; set; }

    [NotNull]
    [Required]
    [Column(Order = 2, TypeName = "text")]
    public string Location { get; set; }
}

public record PictureDto(int id, string location);