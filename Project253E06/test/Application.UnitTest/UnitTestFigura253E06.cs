
using System;
using Xunit;
using Application;
using System.Net.NetworkInformation;

namespace Application.UnitTest
{
    public class UnitTestFigura253E06
    {
        [Theory]
        [InlineData(1.0, 1.0, 6.283)]
        [InlineData(1.5, 2.0, 10.996)]
        [InlineData(2.0, 2.5, 14.137)]
        [InlineData(2.5, 3.0, 17.279)]
        [InlineData(3.0, 3.5, 20.420)]
        [InlineData(3.5, 4.0, 23.562)]
        [InlineData(4.0, 4.5, 26.704)]
        [InlineData(4.5, 5.0, 29.845)]
        [InlineData(5.0, 5.5, 32.987)]
        [InlineData(5.5, 6.0, 36.128)]
        public void TestPerimetro(double a, double b, double perimetro)
        {
            // Arrange – Set up

            // Act – Perform
            double resultado = Figura253E06.Perimetro(a, b);

            // Assert – Verify
            Assert.Equal(resultado, perimetro, precision: 1);
        }

        [Theory]
        [InlineData(1.0, 1.0, 3.142)]
        [InlineData(1.5, 2.0, 9.425)]
        [InlineData(2.0, 2.5, 15.708)]
        [InlineData(2.5, 3.0, 23.562)]
        [InlineData(3.0, 3.5, 32.987)]
        [InlineData(3.5, 4.0, 43.982)]
        [InlineData(4.0, 4.5, 56.549)]
        [InlineData(4.5, 5.0, 70.686)]
        [InlineData(5.0, 5.5, 86.394)]
        [InlineData(5.5, 6.0, 103.673)]
        public void TestArea(double a, double b, double area)
        {
            // Arrange – Set up

            // Act – Perform
            double resultado = Figura253E06.Area(a, b);

            // Assert – Verify
            Assert.Equal(resultado, area, precision: 1);
        }
    }
}

        public class UnitTestFigura253E06
{
        [Theory]
        [InlineData(3.142, 1.0, 3.142)]
        [InlineData(9.425, 1.5, 14.137)]
        [InlineData(15.708, 2.0, 31.416)]
        [InlineData(23.562, 2.5, 58.905)]
        [InlineData(32.987, 3.0, 98.960)]
        [InlineData(43.982, 1.2, 52.779)]
        [InlineData(56.549, 1.8, 101.788)]
        [InlineData(70.686, 2.2, 155.509)]
        [InlineData(86.394, 2.8, 241.903)]
        [InlineData(103.673, 3.5, 362.854)]
        public void TestVolumen(double area, double altura, double volumen)
 {
        // Arrange – Set up

        // Act – Perform
        double resultado = Figura253E06.Volumen(area, altura);

        // Assert – Verify
        Assert.Equal(resultado, volumen, precision: 1);
    }
}