using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SERVICIO_AFECTADO
    {
        public T_MAE_SERVICIO_AFECTADO() { }

        [DataMember]
        public string XID_SERVICIO_AFECTADO { get; set; }
    }
}
