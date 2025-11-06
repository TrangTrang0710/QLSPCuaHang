using System.ComponentModel.DataAnnotations;

namespace QLSPCuaHang.DTOs
{
    public record ProductCreateDtoc
    (
       [Required, MinLength(3)] string Name,
        [Range(0.01, double.MaxValue)] decimal Price,
        [Range(0, int.MaxValue)] int Stock,
        string? Description 
    );
}