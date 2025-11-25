using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BEListaAsientos
    {
        [Serializable]
        public class PoderAsiento
        {
            [DataMember]
            public long transaccion;
            [DataMember]
            public string nroTotalPag;
            [DataMember]
            public List<Asiento> l_Asiento;
            [DataMember]
            public List<Ficha> l_Ficha;
            [DataMember]
            public List<Folio> l_Folio;

            [DataMember]
            public StringBuilder ImagenAsiento;

        }

        [Serializable]
        public class Asiento
        {
            [DataMember]
            public decimal IdImg { get; set; }
            [DataMember]
            public decimal numPag { get; set; }
            [DataMember]
            public string tipo { get; set; }
            [DataMember]
            public List<numeroPaginas> l_NumeroPaginas { get; set; }
        }

        [Serializable]
        public class Ficha
        {
            [DataMember]
            public decimal IdImg { get; set; }
            [DataMember]
            public decimal numPag { get; set; }
            [DataMember]
            public string tipo { get; set; }
            [DataMember]
            public List<numeroPaginas> l_NumeroPaginas { get; set; }

        }

        [Serializable]
        public class Folio
        {
            [DataMember]
            public decimal IdImg { get; set; }
            [DataMember]
            public string numPag { get; set; }
            [DataMember]
            public string tipo { get; set; }
            [DataMember]
            public string pagina { get; set; }

        }

        [Serializable]
        public class numeroPaginas
        {
            [DataMember]
            public string nroPagRef { get; set; }
            [DataMember]
            public string pagina { get; set; }
        }


    }
}
