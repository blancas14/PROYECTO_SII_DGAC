using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BERepresentantesRS
    {
        [DataMember]
        public string TipDocumento { get; set; }

        [DataMember]
        public string NroDocumento { get; set; }

        [DataMember]
        public string ApellidosNombres { get; set; }

        [DataMember]
        public string Cargo { get; set; }

        [DataMember]
        public string FechaOcupaCargo { get; set; }

        [DataMember]
        public string FechaActualizacion { get; set; }
    }
}
