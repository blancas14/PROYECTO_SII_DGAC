using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_INCIDENCIA_SISTEMA
    {
        public T_MAE_INCIDENCIA_SISTEMA() { }

        [DataMember]
        public string XID_INCIDENCIA_SISTEMA { get; set; }
    }
}
