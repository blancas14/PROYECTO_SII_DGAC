using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPIFICACION
    {
        public T_MAE_TIPIFICACION() { }

        [DataMember]
        public string XID_TIPIFICACION { get; set; }

        [DataMember]
        public string XID_TIPIFICACION_VUELO { get; set; }

        [DataMember]
        public string OBS_TIPIFICACION { get; set; }
    }
}
