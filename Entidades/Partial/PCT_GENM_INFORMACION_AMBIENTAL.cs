using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INFORMACION_AMBIENTAL
    {
        public T_GENM_INFORMACION_AMBIENTAL()
        {
        }

        [DataMember]
        public string XID_INFORMACION_AMBIENTAL { get; set; }

        [DataMember]
        public List<T_GEND_INF_GENM_DOC_AMB> l_T_GEND_INF_GENM_DOC_AMB { get; set; }
    }
}
