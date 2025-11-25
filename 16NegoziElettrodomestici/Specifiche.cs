using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16NegoziElettrodomestici
{
    internal class Specifiche
    {
        public string Marca { get; private set; }
        public string Modello { get; private set; }
        public string ClasseEnergetica { get; private set; }

        public Specifiche(string marca, string modello, string classeEnergetica)
        { 
            Marca = marca;
            Modello = modello;
            ClasseEnergetica = classeEnergetica;
        }

        public string InfoSpec()
        {
            return string.Format("Marca: {0}, Modello: {1}, Classe Energetica: {2}", Marca, Modello, ClasseEnergetica);
        }

    }
}
