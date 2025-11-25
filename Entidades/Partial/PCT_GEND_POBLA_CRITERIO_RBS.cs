using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_POBLA_CRITERIO_RBS
    {
        public T_GEND_POBLA_CRITERIO_RBS() { }

        [DataMember]
        public string XID_POBLA_CRITERIO_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string XID_CRITERIO_ESPEC_RBS { get; set; }

        [DataMember]
        public string XID_POBLACION_RBS { get; set; }
    }
}
