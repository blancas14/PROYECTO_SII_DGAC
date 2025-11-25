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
    public partial class T_GEND_ORI_PEL_IDR
    {
        [DataMember]
        public int ID_ORI_PEL_IDR { get; set; }

        [DataMember]
        public int ID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_CODIGO_PELIGRO_RBS { get; set; }

        [DataMember]
        public int ID_ESTADO_RBS { get; set; }
                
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
