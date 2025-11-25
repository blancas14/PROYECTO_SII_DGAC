using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_FASE_MANTENIMIENTO
    {
        public T_MAE_FASE_MANTENIMIENTO() { }

        [DataMember]
        public string XID_FASE_MANTENIMIENTO { get; set; }
    }
}
