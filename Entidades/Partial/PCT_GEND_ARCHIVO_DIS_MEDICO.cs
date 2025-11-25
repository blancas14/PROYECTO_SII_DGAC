using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_DIS_MEDICO
    {
        public T_GEND_ARCHIVO_DIS_MEDICO() { }

        [DataMember]
        public string XID_ARCHIVO_DIS_MEDICO { get; set; }

        [DataMember]
        public string XID_DISCREPANCIA_MEDICO { get; set; }
    }
}
