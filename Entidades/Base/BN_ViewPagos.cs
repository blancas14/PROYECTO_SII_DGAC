using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class BN_ViewPagos
    {
        [DataMember]
        public string tipoDocumento { get; set; }

        [DataMember]
        public string nroDocumento { get; set; }

        [DataMember]
        public string nombreCompleto { get; set; }

        [DataMember]
        public string importe { get; set; }

        [DataMember]
        public string tributo { get; set; }

        [DataMember]
        public string fechaPago { get; set; }

        [DataMember]
        public string horaPago { get; set; }

        [DataMember]
        public string codigoUnicoBN { get; set; }

        [DataMember]
        public string str_FullFecha { get; set; }
    }
}
