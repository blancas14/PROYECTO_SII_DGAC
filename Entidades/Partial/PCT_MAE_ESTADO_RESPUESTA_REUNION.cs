using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_RESPUESTA_REUNION
    {
        public T_MAE_ESTADO_RESPUESTA_REUNION() { }

        [DataMember]
        public string XID_ESTADO_RESPUESTA_REUNION { get; set; }

    }
}
