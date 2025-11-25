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
    public partial class T_GENM_RESPUESTA_REUNION :BEPaginacion
    {
        [DataMember]
        public int ID_RESPUESTA_REUNION { get; set; }

        [DataMember]
        public int ID_DESIGNACION_REUNION { get; set; }

        [DataMember]
        public int ID_ESTADO_RESPUESTA { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string NUM_DOC_TRAMITE { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public string DESC_COMPLEMENTO_DOC { get; set; }

        [DataMember]
        public DateTime FEC_OFICIO { get; set; }

        [DataMember]
        public string RESUMEN_RESPUESTA { get; set; }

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
