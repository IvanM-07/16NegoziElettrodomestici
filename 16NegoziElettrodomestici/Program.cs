using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16NegoziElettrodomestici
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Magazzino magazzino1 = new Magazzino("1200", "12/04/2020", "Luca");
            Magazzino magazzino2 = new Magazzino("1201", "13/06/2021", "Claudio");

            magazzino1.AggiungiProd("6 kg capacità di carico", "samsung", "serie 6", "C", 200.00, "24/11/2024", 6);

            magazzino1.EliminaProd("1002");
            magazzino1.CercaMarca("Samsung");
            magazzino1.VisualizzaProdData();
            magazzino1.VisuaCostoso();
            magazzino1.CostoTot();
        }
    }
}
