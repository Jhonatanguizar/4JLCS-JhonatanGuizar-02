using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace _4JLCS_JhonatanGuizar_02
{
    internal class Coche
    {
        private int gasolina;
        public Coche(int gasolina)
        {
            this.gasolina = gasolina;
            Console.WriteLine("Tenemos" + gasolina + "litros");
        }
        public void arrancar()
        {
            if (gasolina < 0)
            {
                Console.WriteLine("Arranca");
            }
            else
            {
                Console.WriteLine("No arranca");
            }
        }
        public void Conducir()
        {
            if (gasolina > 0)
            {
                gasolina--;
                Console.WriteLine("Quedan" + gasolina + "Litros");
            }
            else
            {
                Console.WriteLine("No se Mueve");
            }


        }
    } 
}

