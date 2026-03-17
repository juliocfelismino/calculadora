using System;
using System.Collections.Generic;
using System.Text;

namespace calculadora
{
    internal class retangulo : formageometrica
    {
        public double Base;
        public double altura;
        public void calcularArea(double Base)
        {
            double area = (Base * altura);
            Console.WriteLine("A área do retângulo é:" + area);
    }
}
