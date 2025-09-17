// exercicio1
Console.WriteLine("exercicios 1: área do triangulo");
int num1, num2, num3, resultado;
Console.WriteLine("insira a primeira nota");
num1 = Convert.ToInt16(Console.ReadLine());


Console.WriteLine("insira a segunda nota");
num2 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("insira a terceira nota");
num3 = Convert.ToInt16(Console.ReadLine());

resultado = (num1 + num2 + num3) / 3;
Console.WriteLine($"a média das notas é: {resultado}");

//exercicio2
Console.WriteLine("exercicios 2: área do triangulo");
Console.WriteLine($"digite a temperatura em celsius:");
double celsius = double.Parse(Console.ReadLine());

double fahrenheit = (celsius * 9 / 5) + 32;
Console.WriteLine($" temperatura em farenheits: {fahrenheit: f2} \n");

// Exercício 3
Console.WriteLine("Exercício 3: Área do Quadrado");
Console.Write("Digite o lado do quadrado: ");
double lado = double.Parse(Console.ReadLine());
double areaQuadrado = lado * lado;
Console.WriteLine($"Área do quadrado: {areaQuadrado:F2}\n");

//exercicio 4
Console.WriteLine("exercicios 4: área do triangulo");
Console.Write("Digite a base do triângulo: ");
double baseTri = double.Parse(Console.ReadLine());
Console.Write("Digite a altura do triângulo: ");
double alturaTri = double.Parse(Console.ReadLine());
double areaTriangulo = (baseTri * alturaTri) / 2;
Console.WriteLine($"Área do triângulo: {areaTriangulo:F2}\n");

// exercício 5

Console.WriteLine("Exercício 5: Área do Círculo");
const double PI = 3.14159;
Console.Write("Digite o raio do círculo: ");
double raio = double.Parse(Console.ReadLine());
double areaCirculo = PI * raio * raio;
Console.WriteLine($"Área do círculo: {areaCirculo:F2}\n");


// exercício 6

Console.WriteLine("Exercício 6: Perímetro do Retângulo");
Console.Write("Digite a largura do retângulo: ");
double largura = double.Parse(Console.ReadLine());
Console.Write("Digite a altura do retângulo: ");
double altura = double.Parse(Console.ReadLine());
double perimetro = 2 * (largura + altura);
Console.WriteLine($"Perímetro do retângulo: {perimetro:F2}\n");








