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
    public partial class T_GENM_INSPECCION_BASE :BEPaginacion
    {
        [DataMember]
        public int ID_INSPECCION_BASE { get; set; }
        
        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }
        
        [DataMember]
        public bool FLG_OFICIO_GENERADO { get; set; }

        [DataMember]
        public bool FLG_OFICIO_VERIFICADO { get; set; }

        [DataMember]
        public int ID_PLAN_VIGI_ANUAL_DS { get; set; }
        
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
