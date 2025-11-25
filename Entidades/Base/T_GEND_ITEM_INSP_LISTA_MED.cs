using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Base
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_ITEM_INSP_LISTA_MED
    {
        [DataMember]
        public int ID_ITEM_INSP_LISTA_MED { get; set; }

        [DataMember]
        public int ID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public int ID_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_RAP_LISTA_DSA { get; set; }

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
