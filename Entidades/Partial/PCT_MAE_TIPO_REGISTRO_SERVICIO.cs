using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_REGISTRO_SERVICIO
    {
        public T_MAE_TIPO_REGISTRO_SERVICIO() { }

        [DataMember]
        public string XID_TIPO_REGISTRO_SERVICIO { get; set; }
    }
}
