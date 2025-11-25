using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_ORIENTACION_LV
    {
        public T_MAE_TIPO_ORIENTACION_LV() { }

        [DataMember]
        public string XID_TIPO_ORIENTACION_LV { get; set; }

        [DataMember]
        public int CANTIDAD { get; set; }

        [DataMember]
        public int TOTAL_PESO { get; set; }

        [DataMember]
        public int TOTAL_PUNTOS { get; set; }
    }
}
