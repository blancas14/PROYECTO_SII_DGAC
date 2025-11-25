using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_VISIBILIDAD
    {
        public T_MAE_TIPO_VISIBILIDAD() { }

        [DataMember]
        public string XID_TIPO_VISIBILIDAD { get; set; }
    }
}
