using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_HCAPACITACION_PERSONAL
    {
        [DataMember]
        public int ID_HCAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public int ID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public int ID_HTRABAJADOR { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

        [DataMember]
        public bool FLG_CONVALIDADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public int ID_CAPACITACION_ORIGEN { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }
        
    }
}
