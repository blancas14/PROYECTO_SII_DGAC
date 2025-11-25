using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_VERSION_EXAMEN_PVE
    {
        [DataMember]
        public string XID_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_EXAMEN_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public List<T_GENM_PREGUNTA_EXAMEN_PVE> Lista_Genm_Pregunta_Examen_Pve { get; set; }
    }
}
