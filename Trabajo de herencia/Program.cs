using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabajo_de_herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            leon leoncito = new leon();
            perro perrito = new perro();
            tortuga tortuguita = new tortuga();
            leoncito.imprime();
            perrito.imprime();
            tortuguita.imprime();
             Console.ReadKey();
        }
    }
    public class Animales
    {
        public string Raza { get; set; }
        public int Numerodepatas { get; set; }
        public Animales() { }
    }
    public class leon : Animales
    {
        public string Colordepiel { get; set; }
        public leon()
        { 
        Raza= "leon";
            Numerodepatas = 4;
            Colordepiel = "amarillo";
        }
        public void imprime()
        {
            Console.WriteLine($"La raza es {Raza} , tengo {Numerodepatas} patas y mi color de piel es {Colordepiel}");
        }
    }
    public class perro : Animales
    {
        public string Colordepiel { get; set; }
        public perro()
        {
            Raza = "Pastor aleman";
            Numerodepatas = 4;
            Colordepiel = "negro";
        }
        public void imprime()
        {
            Console.WriteLine($"La raza es {Raza} , tengo {Numerodepatas} patas y mi color de piel es {Colordepiel}");
        }
    }
    public class tortuga : Animales
    {
        public string Colordepiel { get; set; }
        public tortuga()
        {
            Raza = "Tortuga";
            Numerodepatas = 4;
            Colordepiel = "amarillo";
        }
        public void imprime()
        {
            Console.WriteLine($"La raza es {Raza} , tengo {Numerodepatas} patas y mi color de piel es {Colordepiel}");
        }
    }
}
