using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CATEGORIA_TEMA
    {
        [DataMember]
        public string XID_CATEGORIA_TEMA { get; set; }

        [DataMember]
        public string XID_CATEGORIA_PVE { get; set; }

        [DataMember]
        public string XID_TEMA_PVE { get; set; }

        [DataMember]
        public string COD_CATEGORIA { get; set; }

        [DataMember]
        public string DESC_CATEGORIA { get; set; }

        [DataMember]
        public int NRO_PREGUNTA_CATEGORIA { get; set; }

        [DataMember]
        public string COD_TEMA { get; set; }

        [DataMember]
        public string DESC_TEMA { get; set; }

        [DataMember]
        public int NRO_PREGUNTA_TEMA { get; set; }
    }
}
