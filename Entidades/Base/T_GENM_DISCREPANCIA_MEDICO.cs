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
    public partial class T_GENM_DISCREPANCIA_MEDICO
    {
        [DataMember]
        public int ID_DISCREPANCIA_MEDICO { get; set; }

        [DataMember]
        public int ID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Estado:")]
        public int ID_ESTADO_DISCREPANCIA_DS { get; set; }

        [DataMember]
        public DateTime? FECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public int ID_TIPO_SUSTENTO { get; set; }

        [DataMember]
        public string DOCUMENTO_SUSTENTO { get; set; }

        [DataMember]
        public string OBSERVACION_DISC { get; set; }

        [DataMember]
        public int ID_DISCREP_CRI_COORDI_DS { get; set; }

        [DataMember]
        public int ORDEN { get; set; }
        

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
