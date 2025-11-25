using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public class BEReporteSSP
    {
        [DataMember]
        public T_GENM_PERSONA_JURIDICA o_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public T_GENM_AERONAVE_PA o_T_GENM_AERONAVE_PA { get; set; }

        [DataMember]
        public T_GENM_PERSONAL_AERONAUTICO o_T_GENM_PERSONAL_AERONAUTICO { get; set; }
    }
}
