using AppBlazor.Entities;
using System.ComponentModel.DataAnnotations;
using Xunit;
namespace AppBlazor.Test
{
    public class LIbroFormCLSTest
    {
        private List<ValidationResult> ValidarModelo(object modelo)
        {
            var resultados = new List<ValidationResult>();
            var contexto = new ValidationContext(modelo, null, null);
            Validator.TryValidateObject(modelo, contexto, resultados, true);
            return resultados;
        }

        [Fact]
        public void ValidacionDebeFallarcuandoCamposEstanVacios()
        {
            var libro = new LibroFormCLS();
            var errores = ValidarModelo(libro);

           
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El id debe ser numero positivo"));

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El titulo es requerido"));

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El resumen es requerido"));
        }

        [Fact]
        public void ValidacionDebePasarconDatosCorrectos()
        {
            var libro = new LibroFormCLS
            {
                idlibro = 1,
                titulo = "Libro de prueba",
                resumen = "Este es el resumen del libro de prueba"
            };
            var errores = ValidarModelo(libro);

            Assert.Empty(errores);
        }
    }
}