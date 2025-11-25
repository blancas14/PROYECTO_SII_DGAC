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
    public partial class T_GEND_INSP_CONT_LISTA_PS : BEPaginacion
    {
        [DataMember]
        public int ID_INSP_CONT_LISTA_PS { get; set; }

        [DataMember]
        public int ID_INSPECCION_PS { get; set; }

        [DataMember]
        public int ID_CONTENIDO_LISTA_PS { get; set; }

        [DataMember]
        public bool FLG_RESULTADO { get; set; }
        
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
        public int ID_FACTOR_PS { get; set; }
    }
}
