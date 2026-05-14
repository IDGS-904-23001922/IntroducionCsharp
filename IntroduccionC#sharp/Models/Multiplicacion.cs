using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace IntroduccionCSharp.Models
{
    public class Multiplicacion
    {
        public int Num1 { get; set; }
        public int Num2 { get; set; }

        public int Resultado { get; set; }
        public string Proceso { get; set; }

        public void CalcularMultiplicacion()
        {
            int suma = 0;
            string texto = "";

            for (int contador = 1; contador <= Num2; contador++)
            {
                suma = suma + Num1;

                texto = texto + Num1;

                if (contador < Num2)
                {
                    texto = texto + " + ";
                }
            }

            Resultado = suma;
            Proceso = texto + " = " + Resultado;
        }
    }
}