using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CONCEPTO_EVAL_PRACTICA
    {
        public T_GENM_CONCEPTO_EVAL_PRACTICA() { }

        [DataMember]
        public string XID_CONCEPTO_EVAL_PRACTICA { get; set; }

        [DataMember]
        public string XID_TRAMITE_EVAL_PRACTICA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }
    }
}
