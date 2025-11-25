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
    public partial  class T_GEND_PROCESO_CERTIFICACION : BEPaginacion
    {
        [DataMember]
        public int ID_PROCESO_CERTIFICACION { get; set; }

        [DataMember]
        public int ID_CETIFICACION { get; set; }

        [DataMember]
        public int ID_HPERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_FASE_CERTIFICACION { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_SUBCLASIFICA_CERT_GIRO { get; set; }

        [DataMember]
        public string MATRICULA_AERONAVE { get; set; }

        [DataMember]
        public int ID_RAP { get; set; }

        [DataMember]
        public int ID_AUTORIZACION { get; set; }

        [DataMember]
        public DateTime FEC_INICIO_PROCESO { get; set; }

        [DataMember]
        public string OBSERVACION_PROCESO { get; set; }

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

        [DataMember]
        public string DIRECCION { get; set; }

    }
}
