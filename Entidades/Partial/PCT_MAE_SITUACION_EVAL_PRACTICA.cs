using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SITUACION_EVAL_PRACTICA
    {
        public T_MAE_SITUACION_EVAL_PRACTICA() { }

        [DataMember]
        public string XID_SITUACION_EVAL_PRACTICA { get; set; }
    }
}
