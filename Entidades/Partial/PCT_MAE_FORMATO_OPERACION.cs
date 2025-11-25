using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_FORMATO_OPERACION
    {
        public T_MAE_FORMATO_OPERACION() { }

        [DataMember]
        public string XID_FORMATO_OPERACION { get; set; }
    }
}
