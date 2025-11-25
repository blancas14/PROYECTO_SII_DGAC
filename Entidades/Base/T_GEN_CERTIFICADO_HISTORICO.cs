using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEN_CERTIFICADO_HISTORICO : BEPaginacion
    {
        [DataMember]
        public int ID_CERTIFICACION { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_GIRO { get; set; }
        [DataMember]
        public int ID_RAP { get; set; }
        [DataMember]
        public string FASE { get; set; }
        [DataMember]
        public int ID_ESTADO_AUTO_CERT { get; set; }
        [DataMember]
        public string RESOLUCION_DIRECTORIAL { get; set; }
        [DataMember]
        public string NRO_CERTIFICADO { get; set; }
        [DataMember]
        public bool FLG_OPSPECS { get; set; }
        [DataMember]
        public string DIRECCION_CERTIFICACION { get; set; }
        [DataMember]
        public DateTime FECHA_INICIAL { get; set; }
        [DataMember]
        public DateTime? FECHA_CERTIFICADO { get; set; }
        [DataMember]
        public DateTime? FECHA_CADUCIDAD { get; set; }
        [DataMember]
        public string NOMBRE_BASE_PRINCIPAL { get; set; }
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
