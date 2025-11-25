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
    public partial class T_GENM_RESPUESTA_RAI
    {
        [DataMember]
        public int ID_RESPUESTA_RAI { get; set; }

        [DataMember]
        public int ID_DATOS_RAI { get; set; }

        [DataMember]
        public int ID_AREA_RAI { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public int ID_AREA_RAI_DERIVA { get; set; }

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
