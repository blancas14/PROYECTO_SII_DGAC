using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AERODROMO_SECCION
    {
        [DataMember]
        public int ID_AERODROMO_SECCION { get; set; }

        [DataMember]
        public int ID_SECCION_AERODROMO { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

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
    }
}
