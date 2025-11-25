using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_ROTOR_PRINCIPAL_NO
    {
        public T_GENM_DATOS_ROTOR_PRINCIPAL_NO()
        {
        }
        [DataMember]
        public string XID_DATOS_ROTOR_PRINCIPAL_NO { get; set; }

        [DataMember]
        public string XID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_FABRICANTE_ROT_PRI { get; set; }

        [DataMember]
        public string XID_MODELO_ROT_PRI { get; set; }

        [DataMember]
        public string DESC_FABRICANTE_ROT_PRI { get; set; }

        [DataMember]
        public string DESC_MODELO_ROT_PRI { get; set; }
    }
}
