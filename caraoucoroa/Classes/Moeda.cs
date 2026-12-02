using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace caraoucoroa.Classes
{
    internal class Moeda
    {

        private Random _random;

        public Moeda()
        {
            _random = new Random();
        }

        public string Sortear()
        {
            int numero = _random.Next(2);

            if (numero == 0)
            {
                return "Cara";
            }
            else
            {
                return "Coroa";
            }
        }

        public bool Ganhou(string escolhaUsuario, string resultadoSorteio)
        {
            return escolhaUsuario == resultadoSorteio;
        }

    }
}
