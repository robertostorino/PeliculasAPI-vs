using PeliculasAPI_vs.Validaciones;
using System.ComponentModel.DataAnnotations;

namespace PeliculasAPI_vs.Entidades
{
    public class Genero
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(10, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        [PrimeraLetraMayuscula] // Al colocar [PrimeraLetraMayuscula] sobre la propiedad, entonces vinculo su valor con value de la validación
        public required string Nombre { get; set; }

    }
}
