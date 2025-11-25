using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_EXPLOTADOR_SERVICIO
    {
        [DataMember]
        public int ID_EXPLOTADOR_SERVICIO { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public DateTime FECHA_INICIO { get; set; }
        [DataMember]
        public DateTime FECHA_FIN { get; set; }
        [DataMember]
        public bool FLG_PROPIETARIO { get; set; }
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
