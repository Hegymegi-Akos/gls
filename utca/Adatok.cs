using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace utca
{
    public class Adatok
    {
        public DateTime Datum { get; private set; }
        public string SoforNeve { get; private set; }
        public int NapiKilometer { get; private set; }
        public int CsomagSzam { get; private set; }
        public int NapiFogyasztas { get; private set; }
        public Adatok(string sor)
        {
            string[] temp = sor.Split(";");
            Datum = DateTime.Parse(temp[0]);
            SoforNeve = temp[1];
            NapiKilometer = int.Parse(temp[2]);
            CsomagSzam = int.Parse(temp[3]);
            NapiFogyasztas = int.Parse(temp[4]);

        }

        public void Modosito(Adatok mireModositjuk)
        {
            Datum = mireModositjuk.Datum;
            SoforNeve = mireModositjuk.SoforNeve;
            NapiKilometer = mireModositjuk.NapiKilometer;
            CsomagSzam = mireModositjuk.CsomagSzam;
            NapiFogyasztas = mireModositjuk.NapiFogyasztas;
        }
    }
}