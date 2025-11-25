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
    public partial class T_GEND_CATEGORIA_TEMA : BEPaginacion
    {
        [DataMember]
        public int ID_CATEGORIA_TEMA { get; set; }

        [DataMember]
        public int ID_CATEGORIA_PVE { get; set; }

        [DataMember]
        public int ID_TEMA_PVE { get; set; }

        [DataMember]
        public int NRO_PREGUNTA_CATEGORIA_TEMA { get; set; }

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
