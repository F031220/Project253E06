using System;
using Xunit;
using Application;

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
            double resultado = Figura253E06.Perimetro(a,b);
           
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