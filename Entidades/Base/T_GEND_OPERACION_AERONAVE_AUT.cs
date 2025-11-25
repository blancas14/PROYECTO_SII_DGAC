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
    public partial class T_GEND_OPERACION_AERONAVE_AUT
    {
        [DataMember]
        public int ID_OPERACION_AERONAVE_AUT { get; set; }

        [DataMember]
        public int ID_MATERIAL_AERONAUTICO { get; set; }

        [DataMember]
        public int ID_PERMISO_OPERACION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
