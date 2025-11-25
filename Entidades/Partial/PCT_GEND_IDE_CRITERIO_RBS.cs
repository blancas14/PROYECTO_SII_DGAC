using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_IDE_CRITERIO_RBS
    {
        public T_GEND_IDE_CRITERIO_RBS() { }

        [DataMember]
        public string XID_IDE_CRITERIO_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string XID_CRITERIO_IDE_RBS { get; set; }

        [DataMember]
        public string XID_NIVEL_IDE_RBS { get; set; }
    }
}
