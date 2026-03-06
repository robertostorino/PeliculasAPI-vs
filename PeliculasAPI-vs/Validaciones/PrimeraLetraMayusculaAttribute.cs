using System.ComponentModel.DataAnnotations;

namespace PeliculasAPI_vs.Validaciones
{
    public class PrimeraLetraMayusculaAttribute: ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // IMPORTANTE: Al colocar [PrimeraLetraMayuscula] sobre la propiedad, entonces vinculo su valor con value 
            // Aquí dentro puedo realizar mi validación
            
            if (value is null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var primeraLetra = value.ToString()![0].ToString(); // Toma el primer caracter, que es un char, y le hago el ToString para que sea un string.

            if (primeraLetra != primeraLetra.ToUpper()) 
            {
                return new ValidationResult("La primera letra debe ser mayúscula");
            }

            return ValidationResult.Success;
        }
    }
}
