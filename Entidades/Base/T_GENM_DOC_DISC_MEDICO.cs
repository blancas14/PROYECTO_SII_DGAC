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
    public partial class T_GENM_DOC_DISC_MEDICO
    {
        [DataMember]
        public int ID_DOC_DISC_MEDICO { get; set; }

        [DataMember]
        public int ID_TIPO_DOCU_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO_DS { get; set; }

        [DataMember]
        public int ID_OFICIO_REFERENCIA { get; set; }

        [DataMember]
        public int ID_DISCREPANCIA_MEDICO { get; set; }

        [DataMember]
        public int ID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public string NRO_DOC { get; set; }

        [DataMember]
        public DateTime FEC_DOCUMENTO { get; set; }

        [DataMember]
        public DateTime FEC_EXTENSION { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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
