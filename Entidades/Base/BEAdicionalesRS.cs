using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BEAdicionalesRS
    {
        [DataMember]
        public string RRPP { get; set; }

        [DataMember]
        public string Fec_Actualizacion { get; set; }

        [DataMember]
        public string Fec_Baja { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public string NumeroRegistro { get; set; }

    }
}
