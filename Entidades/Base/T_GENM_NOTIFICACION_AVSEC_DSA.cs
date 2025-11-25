using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_NOTIFICACION_AVSEC_DSA
    {
        [DataMember]
        public int ID_NOTIFICACION_AVSEC_DSA { get; set; }

        [DataMember]
        public int ID_TIPO_NOTIFICACION_DSA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }
        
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
        public string CORREO { get; set; }
    }
}
