using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AREA_RAI
    {
        public T_GEND_AREA_RAI() { }

        [DataMember]
        public string XID_AREA_RAI { get; set; }

        [DataMember]
        public string XID_DATOS_RAI { get; set; }

        [DataMember]
        public string XID_AREA_RESTRICTIVA_RAI { get; set; }

        [DataMember]
        public string XID_SITUACION_NOTIFICACION { get; set; }
    }
}
