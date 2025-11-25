using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_INSPECCION_BASE_DETALLE: BEPaginacion
    {
        [DataMember]
        public int ID_INSPECCION_BASE_DETALLE { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PLAN_VIGI_ANUAL_DS { get; set; }

        [DataMember]
        public int ID_ACTIVIDAD { get; set; }

        [DataMember]
        public int ID_INSPECCION { get; set; }

        [DataMember]
        public int ID_INSPECCION_BASE { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }
    }
}
