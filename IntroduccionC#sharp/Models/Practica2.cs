using System;
using System.Collections.Generic;
using System.Text;

namespace EjemploCsharp
{
    internal class Practica2
    {
        String nombre;
        private int edad;
        protected String carrera;

        public void ingresardatos()
        {
            Console.WriteLine("Ingresa tu nombre");
            nombre = Console.ReadLine();
            Console.WriteLine("ingresa tu edad");
            edad = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("ingresa tu carrera");
            carrera = Console.ReadLine();
        }
        public void Mostrardatos()
        {
            Console.WriteLine("Nombre " + nombre);
            Console.WriteLine("Edad " + edad);
            Console.WriteLine("Carrera " + carrera);

        }

        public void Main(String[] args)
        {
            Practica2 p2 = new Practica2();
            p2.ingresardatos();
            p2.Mostrardatos();
        }
    }
}
