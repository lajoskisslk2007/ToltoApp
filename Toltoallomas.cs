using System;
using System.Collections.Generic;
using System.Text;

namespace ToltoApp
{
    public class Toltoallomas
    {
        public string Azonosito { get; set; }
        public string Varos { get; set; }
        public string Tipus { get; set; }
        public int TeljesitmenyKW { get; set; }
        public int NapiToltesDb { get; set; }
        public int ArFtKWh { get; set; }
        public bool Uzemel { get; set; }

        public Toltoallomas (string Azonosito,string Varos, string Tipus, int TeljesitmenyKW,int NapiToltesDb,int ArFtKWh,bool Uzemel)
        {
            this.Azonosito = Azonosito;
            this.Varos = Varos;
            this.Tipus = Tipus;
            this.TeljesitmenyKW = TeljesitmenyKW;
            this.NapiToltesDb = NapiToltesDb;
            this.ArFtKWh = ArFtKWh;
            this.Uzemel = Uzemel;
        }
        public override string ToString()
        {
            return $"[{Azonosito}] - [{Varos}] ([{Tipus}] - [{TeljesitmenyKW}]) | töltés: [{NapiToltesDb}] db | Ár: [{ArFtKWh}] Ft/kWh ";
        }

    }
}
