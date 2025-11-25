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
    public partial class T_GEND_AUTORIZACION_AMPLIACION
    {
        [DataMember]
        public int ID_AUTORIZACION_AMPLIACION { get; set; }
        [DataMember]
        public int ID_AUTORIZACION { get; set; }
        [DataMember]
        public DateTime FECHA_INICIO { get; set; }
        [DataMember]
        public DateTime FECHA_FIN { get; set; }
        [DataMember]
        public string RESOLUCION_DIRECTORIAL { get; set; }
        [DataMember]
        public DateTime FECHA_RESOLUCION { get; set; }
        [DataMember]
        public DateTime FECHA_PUBLICACION_PERUANO { get; set; }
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
