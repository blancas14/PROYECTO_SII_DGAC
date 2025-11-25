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
    public partial class T_GENM_SOLICITANTE_PA : BEPaginacion
    {
        [DataMember]
        public Int32 ID_SOLICITANTE_PA { get; set; }

        [DataMember]
        public Int32 ID_AERONAVE_PA { get; set; }

        [DataMember]
        public Int32 ID_CONDICION_SOLIC_PA { get; set; }

        [DataMember]
        public Int32 ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public Int32 ID_PERSONA_NATURAL_REPRE { get; set; }

        [DataMember]
        public Int32 ID_CONTACTO { get; set; }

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
