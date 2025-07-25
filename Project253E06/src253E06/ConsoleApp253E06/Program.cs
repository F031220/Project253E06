double a = 5;
double b = 3;
double semieje = 5;
double altura = 10;
double perimetro = Application.Figura253E06.Perimetro(a, b);
double area = Application.Figura253E06.Area(a, b);
double volumen = Application.Figura253E06.Volumen(area, altura);         

Console.WriteLine($"El perímetro de un elipse de semieje {a}cm y {b}cm es aproximadamente {perimetro:F2}cm");
Console.WriteLine($"El área de un elipse de semieje {a}cm y {b}cm es {area:F2}cm²");
Console.WriteLine($"El volumen de un elipse de {semieje}cm por semieje y {altura}cm de altura es {volumen}cm3");