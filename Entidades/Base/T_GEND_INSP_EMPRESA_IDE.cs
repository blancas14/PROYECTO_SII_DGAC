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
    public partial class T_GEND_INSP_EMPRESA_IDE : BEPaginacion
    {
        [DataMember]
        public int ID_INS_EMPRESA_IDE { get; set; }

        [DataMember]
        public int ID_BANDEJA_IDE { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public DateTime? FECHA_CADUCIDAD { get; set; }

        [DataMember]
        public int NRO_CORRELATIVO { get; set; }

    }
}
