using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_LISTA_PRUEBA_SEGURIDAD
    {
        [DataMember]
        public string XID_LISTA_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XID_TIPO_PRUEBA_SEGURIDAD { get; set; }
    }
}
