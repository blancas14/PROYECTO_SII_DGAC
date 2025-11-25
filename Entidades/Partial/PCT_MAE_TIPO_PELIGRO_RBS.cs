using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_PELIGRO_RBS
    {
        public T_MAE_TIPO_PELIGRO_RBS() { }

        [DataMember]
        public string XID_TIPO_PELIGRO_RBS { get; set; }

        [DataMember]
        public int TOTAL { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string NRO_CERTIFICADO { get; set; }

    }
}
