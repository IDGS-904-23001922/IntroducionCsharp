using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IntroduccionCSharp.Models
{
    public class Distancia
    {
        public double X1 { get; set; }
        public double Y1 { get; set; }

        public double X2 { get; set; }
        public double Y2 { get; set; }

        public double Resultado { get; set; }

        public void CalcularDistancia()
        {
            double x = X2 - X1;
            double y = Y2 - Y1;

            Resultado = Math.Sqrt((x * x) + (y * y));
        }
    }
}