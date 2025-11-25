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
    public partial class T_GEND_HDESIGNACION_RESPUESTA : BEPaginacion
    {
        [DataMember]
        public int ID_HDESIGNACION_RESPUESTA { get; set; }

        [DataMember]
        public int ID_DESIGNACION_REUNION { get; set; }

        [DataMember]
        public int ID_ITEM_GIRO_AREA { get; set; }

        [DataMember]
        public int PASO { get; set; }

        [DataMember]
        public string FLG_PRESENTO { get; set; }

        [DataMember]
        public string FLG_ACEPTACION { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        public string NUM_DOC_TRAMITE { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public string DESC_COMPLEMENTO { get; set; }

        [DataMember]
        public DateTime FEC_OFICIO { get; set; }

        [DataMember]
        public string STR_FEC_OFICIO { get; set; }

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
