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
    public partial class T_GENM_ORGANIGRAMA_PER
    {
        [DataMember]
        public int ID_ORGANIGRAMA_PER { get; set; }

        [DataMember]
        public int ID_DIRECCION_MTC_RRHH { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA_RRHH { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_ORGANIGRAMA_ORIGEN { get; set; }

        [DataMember]
        public string FLG_DG { get; set; }

        [DataMember]
        public string FLG_DL { get; set; }

        [DataMember]
        public string FLG_CT { get; set; }

        [DataMember]
        public string DEPENDENCIA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
