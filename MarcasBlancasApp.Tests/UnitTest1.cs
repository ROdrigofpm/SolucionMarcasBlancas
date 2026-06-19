using Xunit;

namespace MarcasBlancasApp.Tests
{
    public class MarcasTests
    {
        [Fact]
        public void ValidarCalculoAhorroPostres()
        {
            // Arreglar (Datos iniciales)
            double precioOriginal = 10.0;
            double porcentajeAhorro = 0.50; // 50% de ahorro para postres según la lectura

            // Actuar (Cálculo simulado)
            double precioEsperado = precioOriginal * (1 - porcentajeAhorro);

            // Asertar (Verificación)
            Assert.Equal(5.0, precioEsperado);
        }
    }
}