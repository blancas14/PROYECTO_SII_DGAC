using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TRASLADAR_RAI
    {
        public T_GEND_TRASLADAR_RAI() { }

        [DataMember]
        public string XID_TRASLADAR_RAI { get; set; }

        [DataMember]
        public string XID_REPORTE_RAI { get; set; }

        [DataMember]
        public string DESC_CT { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public int ID_PERFIL { get; set; }

    }
}
