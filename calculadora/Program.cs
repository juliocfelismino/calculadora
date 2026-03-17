using calculadora;

//formageometrica forma = new formageometrica();
//forma.cor = "Rosa";
//forma.vizualizarCor(forma.cor);

circulo objcirculo = new circulo();
Console.WriteLine("Qual a cor do circulo?");
objcirculo.cor = Console.ReadLine();
Console.WriteLine("Qual o raio do circulo?");
objcirculo.raio = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O circulo é da cor: + objcirculo.cor");
objcirculo.calcularArea(objcirculo.raio);

retangulo objretangulo = new retangulo();
Console.WriteLine("Qual a cor do retângulo?");
objretangulo.cor = Console.ReadLine();
Console.WriteLine("Qual a base do retângulo?");
objretangulo.Base = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Qual a altura do retângulo?");
Console.WriteLine("O retângulo é da cor: + objretangulo.cor");
objretangulo.calculaArea(objretangulo.Base);

triangulo objtriangulo = new triangulo();
Console.WriteLine("Qual a cor do triângulo?");
objtriangulo.cor = Console.ReadLine();
Console.WriteLine("Qual a base do triângulo?");
objretangulo.Base = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Qual a altura do triângulo?");
objretangulo.altura = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O triângulo é da cor:" + objtriangulo.cor);
objtriangulo.CalcularArea(objtriangulo.Base);