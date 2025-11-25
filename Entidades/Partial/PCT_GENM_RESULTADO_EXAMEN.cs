using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESULTADO_EXAMEN
    {
        public T_GENM_RESULTADO_EXAMEN() { }
        
        [DataMember]
        public string XID_RESULTADO_EXAMEN { get; set; }

        [DataMember]
        public string DESC_LOCAL_MEDICO { get; set; }

        [DataMember]
        public string DESC_TIPO_EXAMEN_MEDICO { get; set; }

        [DataMember]
        public string DESC_TIPO_RESULTADO_EXAMEN { get; set; }

        [DataMember]
        public string DESC_TIPO_CONTROL_MEDICO { get; set; }
    }
}
