using System;
using System.Collections.Generic;
using System.Text;

namespace Diakok_JSON
{
    public class Nev
    {
        public string KeresztNev { get; set; }

        public string VezetekNev { get; set; }

        public Nev(string keresztNev, string VezetekNev)
        {
            KeresztNev = keresztNev;
            VezetekNev = VezetekNev;
            }
    }

    
    public class Diak
    {
        public Diak(Nev név, string telefonszam, string emailcim, int zsebpenz, string telefonTipus)
        {
            Név = név;
            this.telefonszam = telefonszam;
            this.emailcim = emailcim;
            this.zsebpenz = zsebpenz;
            this.telefonTipus = telefonTipus;
        }

        public Nev Név {  get; set; }
        public string telefonszam {  get; set; }

        public string emailcim { get; set; }

        public int zsebpenz {  get; set; }

        public string telefonTipus { get; set; }
    }
}
