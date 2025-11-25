using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_META_OACI
    {
        public T_GENM_META_OACI() { }

        [DataMember]
        public string XID_META_OACI { get; set; }

        [DataMember]
        public string XFECHA_META_INICIO { get; set; }

        [DataMember]
        public string XFECHA_META_FINAL { get; set; }

        [DataMember]
        public int ID_SEGUIMIENTO { get; set; }

        [DataMember]
        public bool FLG_EDITAR { get; set; }

        [DataMember]
        public int ANIO_MES_META { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }
    }
}
