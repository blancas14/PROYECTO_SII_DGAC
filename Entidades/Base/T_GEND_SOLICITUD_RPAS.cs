using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_SOLICITUD_RPAS : BEPaginacion
    {
        [DataMember]
        public int ID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public int CONT_SOLICITUD { get; set; }
        [DataMember]
        public string STR_EXPEDIENTE { get; set; }
        [DataMember]
        public string STR_FEC_SOLICITUD { get; set; }
        [DataMember]
        public string NUMERO_DOC { get; set; }
        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }
        [DataMember]
        public string NOM_SOLICITANTE { get; set; }
        [DataMember]
        public string STR_TIPO_ACTIVIDAD { get; set; }
        [DataMember]
        public int ID_TIPO_ACTIVIDAD { get; set; }
        [DataMember]
        public int ID_ESTADO_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public int ID_TIPO_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public DateTime FEC_SOLICITUD { get; set; }
        
    }
}
