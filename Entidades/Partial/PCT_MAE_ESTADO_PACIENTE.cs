using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_PACIENTE
    {
        public T_MAE_ESTADO_PACIENTE()
        { }

        [DataMember]
        public string XID_ESTADO_PACIENTE { get; set; }
    }
}
