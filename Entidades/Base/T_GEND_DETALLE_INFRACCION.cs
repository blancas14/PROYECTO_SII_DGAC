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
    public partial class T_GEND_DETALLE_INFRACCION : BEPaginacion
    {
        [DataMember]
        public int ID_DETALLE_INFRACCION {get; set;}

        [DataMember]
        public int ID_INFRACCION {get; set;}

        [DataMember]
        public string NUM_PASO { get; set; }

        [DataMember]
        public int ID_RUTA_INFRACCION { get; set; }

        [DataMember]
        public int ID_ESTADO_INFRACCION { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_INFRACCION { get; set; }

        [DataMember]
        public string NUM_DOCU { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }
        
        [DataMember]
        public string SEGMENT_DOC { get; set; }

        [DataMember]
        public DateTime FEC_EMISION { get; set; }

        [DataMember]
        public string STR_FEC_EMISION { get; set; }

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
