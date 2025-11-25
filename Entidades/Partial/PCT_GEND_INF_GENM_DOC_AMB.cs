using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_INF_GENM_DOC_AMB
    {
        public T_GEND_INF_GENM_DOC_AMB()
        {
        }

        [DataMember]
        public string XID_INF_GENM_DOC_AMB { get; set; }

        [DataMember]
        public string XID_DOCUMENTO_AMBIENTAL { get; set; }

        [DataMember]
        public string XID_INFORMACION_AMBIENTAL { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
