using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public class BETitularidadSunarp
    {
        [DataMember]
        public string registro { get; set; }

        [DataMember]
        public string libro { get; set; }

        [DataMember]
        public string apPaterno { get; set; }

        [DataMember]
        public string apMaterno { get; set; }

        [DataMember]
        public string nombre { get; set; }

        [DataMember]
        public string razonSocial { get; set; }

        [DataMember]
        public string tipoDocumento { get; set; }

        [DataMember]
        public string numeroDocumento { get; set; }

        [DataMember]
        public string numeroPartida { get; set; }

        [DataMember]
        public string numeroPlaca { get; set; }

        [DataMember]
        public string estado { get; set; }

        [DataMember]
        public string zona { get; set; }

        [DataMember]
        public string oficina { get; set; }

        [DataMember]
        public string mensaje { get; set; }

        [DataMember]
        public string direccion { get; set; }
    }
}
