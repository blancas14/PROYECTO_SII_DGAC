using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_AERONAVE_RPAS
    {
        [DataMember]
        public string XID_AERONAVE_RPAS { get; set; }

        [DataMember]
        public string XID_MODELO_RPAS { get; set; }

        [DataMember]
        public string XID_MARCA_RPAS { get; set; }

        [DataMember]
        public string XID_PAIS_FAB { get; set; }

        [DataMember]
        public string XID_TIPO_MOTOR_RPAS { get; set; }
    }
}
