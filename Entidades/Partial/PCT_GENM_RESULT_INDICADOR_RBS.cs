using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESULT_INDICADOR_RBS
    {
        public T_GENM_RESULT_INDICADOR_RBS() { }

        [DataMember]
        public string XID_RESULT_INDICADOR_RBS { get; set; }

        [DataMember]
        public string XID_INDICADOR_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS_PRE { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS_PRE { get; set; }


    }
}
