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
    public partial class T_GENM_SUSPENSION_PV_DS
    {
        [DataMember]
        public int ID_SUSPENSION_PV_DS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_PLAN_VIGILANCIA_DS { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO_BAJA { get; set; }

        [DataMember]
        public DateTime FECHA_SUSPENSION { get; set; }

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

        [DataMember]
        public string MOTIVO { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }


    }
}
