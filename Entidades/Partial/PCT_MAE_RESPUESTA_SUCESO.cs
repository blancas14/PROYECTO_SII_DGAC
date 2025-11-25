using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_RESPUESTA_SUCESO
    {
        public T_MAE_RESPUESTA_SUCESO() { }

        [DataMember]
        public string XID_RESPUESTA_SUCESO { get; set; }
    }
}
