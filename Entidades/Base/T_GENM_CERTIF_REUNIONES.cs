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
    public partial class T_GENM_CERTIF_REUNIONES : BEPaginacion
    {
        [DataMember]
        public int ID_CERTIF_REUNINES { get; set; }

        [DataMember]
        public int ID_PROCESO_CERTIFICACION { get; set; }

        [DataMember]
        public string NUM_EXPEDIENTE { get; set; }

        [DataMember]
        public string DOC_STD { get; set; }

        [DataMember]
        public string DOC_NUM_ORIGEN_STD { get; set; }

        [DataMember]
        public string FEC_INGRESO { get; set; }

        [DataMember]
        public string DOC_SOLICITANTE_STD { get; set; }

        [DataMember]
        public string ASUNTO_DOC_STD { get; set; }

        [DataMember]
        public string OBS_REUNION { get; set; }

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
        public bool FLG_EDITAR { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public bool FLG_DESIGNADO { get; set; }
    }
}
