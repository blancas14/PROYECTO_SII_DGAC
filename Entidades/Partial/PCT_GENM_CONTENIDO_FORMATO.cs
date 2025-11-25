using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CONTENIDO_FORMATO
    {
        public T_GENM_CONTENIDO_FORMATO() { }

        [DataMember]
        public string XID_CONTENIDO_FORMATO { get; set; }

        [DataMember]
        public string XID_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        public string DESC_FORMATO { get; set; }

        [DataMember]
        public int ID_ITEM_DOCUMETO_AMBIENTAL { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public int ID_TIPO_IMPACTO_AMBIENTAL { get; set; }

        [DataMember]
        public int ID_GRADO_AMBIENTAL { get; set; }
    }
}
