using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_PV_SITUACION_PERMISO
    {
        public T_MAE_PV_SITUACION_PERMISO() { }

        [DataMember]
        public string XID_PV_SITUACION_PERMISO { get; set; }
        [DataMember]
        public T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO { get; set; }
    }
}
