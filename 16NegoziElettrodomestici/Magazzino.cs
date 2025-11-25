using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16NegoziElettrodomestici
{
    internal class Magazzino
    {
        List<Prodotto> elenco;

        public string Codice { get; private set; }

        private DateTime dataApertura;
        public string DataApertura
        {
            get { return dataApertura.ToShortDateString(); }
            private set
            {
                if (!DateTime.TryParse(value, out dataApertura))
                    dataApertura = DateTime.Now;
            }
        }

        public string NomeResponsabile { get; private set; }

        public Magazzino(string codice, string dataApertura, string nomeResponsabile)
        {
            elenco= new List<Prodotto>();
            Codice = codice;
            DataApertura = dataApertura;
            NomeResponsabile= nomeResponsabile;
        }

        public void AggiungiProd(string descrizione, string marca, string modello, string classeEnergetica, double prezzo, string dataProd, int qta)
        {
            elenco.Add(new Prodotto(descrizione, marca, modello, classeEnergetica, prezzo, dataProd, qta));
        }

        public bool EliminaProd(string codice)
        {
            Prodotto prodotto = elenco.Find(prodotto => prodotto.Codice.Equals(codice));
            if (prodotto!=null)
            {
                elenco.Remove(prodotto);
                return true;
            }
            return false;
        }

        public void CercaMarca(string marca)
        {
            List<Prodotto> prodotti = elenco.FindAll(prodotto=>prodotto.Spec.Marca.Equals(marca));
        }

        public string VisualizzaProdData()
        {
            string s=string.Empty;
            elenco.ForEach((prodotto =>
            {
                if (prodotto.DataProd.Equals(dataApertura))
                {
                    s += prodotto.InfoProd() + "\n";
                }
            }));
            return s;
        }


        public void VisuaCostoso()
        {
            double max = 0;
            elenco.ForEach(prodotto =>
            {
                if (prodotto.Prezzo > max)
                {
                    max = prodotto.Prezzo;
                }
            });
            foreach (Prodotto p in elenco)
            {
                if (p.Equals(max))
                    p.InfoProd();
            }
        }

        public double CostoTot()
        {
            double tot=0;
            elenco.ForEach(prodotto =>
            {
                tot += prodotto.Prezzo;
            });
            return tot;
        }
        
    }
}
