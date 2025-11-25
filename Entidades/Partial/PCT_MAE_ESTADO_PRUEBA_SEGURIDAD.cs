using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_PRUEBA_SEGURIDAD
    {
        public T_MAE_ESTADO_PRUEBA_SEGURIDAD() { }

        [DataMember]
        public string XID_ESTADO_PRUEBA_SEGURIDAD { get; set; }
    }
}
