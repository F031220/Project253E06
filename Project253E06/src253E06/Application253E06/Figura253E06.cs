using System;

namespace Application;

public class Figura253E06
{
    public static double Perimetro(double a,double b)
    {
        double perimetro = Math.PI * (a + b);
        return perimetro;
    }
    public static double Area(double a, double b)
    {
        double pi = Math.PI;
        double area = pi * a * b;
        return area;
    }

    public static double Volumen(double area, double altura)
    {
        double volumen = area * altura;
        return volumen;

    }
}