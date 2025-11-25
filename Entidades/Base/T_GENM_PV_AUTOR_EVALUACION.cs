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
    public partial class T_GENM_PV_AUTOR_EVALUACION : BEPaginacion
    {
        [DataMember]
        public int ID_PV_AUTOR_EVALUACION { get; set; }
        [DataMember]
        public int ID_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        public int ID_USUARIO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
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
