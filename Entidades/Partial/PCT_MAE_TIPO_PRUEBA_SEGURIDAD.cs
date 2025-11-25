using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_PRUEBA_SEGURIDAD
    {
        public T_MAE_TIPO_PRUEBA_SEGURIDAD(){}

        [DataMember]
        public string XID_TIPO_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }
    }
}
