using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16NegoziElettrodomestici
{
    internal class Prodotto
    {
        private static int cod;
        public Prodotto()
        {
            cod = 0;
        }

        public string Descrizione { get; private set; }

        private Specifiche spec;
        public Specifiche Spec { get; private set; }

        private double prezzo;
        public double Prezzo
        {
            get { return prezzo; }
            private set
            {
                if (value >= 0.1)
                    prezzo = value;
                prezzo = 0.1;
            }
        }

        private DateTime dataProd;
        public string DataProd
        {
            get { return dataProd.ToShortDateString(); }
            private set
            {
                if(!DateTime.TryParse(value, out dataProd))
                    dataProd=DateTime.Now;
            }
        }

        private int qta;
        public int Qta
        {
            get { return qta; }
            private set
            {
                if (value > 1)
                    qta = value;
                qta = 1;
            }
        }

        private int codice;
        public int Codice
        {
            get { return codice; }
            private set { codice = value; }
        }

        public Prodotto(string descrizione, string marca, string modello, string classeEnergetica, double prezzo, string dataProd, int qta)
        {
            codice = cod++;
            Descrizione = descrizione;
            Specifiche spec = new Specifiche( marca,  modello,  classeEnergetica);
            Prezzo = prezzo;
            DataProd = dataProd;
            Qta = qta;
        }

        public string InfoProd()
        {
            return string.Format("Codice: {0}\nDescrizione: {1}\nSpecifiche: {2}\nPrezzo: {3}\nData Produzione: {4}\nQuantità: {5}\n", Codice, Descrizione, spec.InfoSpec(), Prezzo, DataProd, Qta);
        }
    }
}
