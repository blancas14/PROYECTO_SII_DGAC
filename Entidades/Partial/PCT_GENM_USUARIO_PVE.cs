using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_USUARIO_PVE
    {
        [DataMember]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        public string XFEC_ULTIMO_LOGIN { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }
    }
}
