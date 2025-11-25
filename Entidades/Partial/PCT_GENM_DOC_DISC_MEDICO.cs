using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DOC_DISC_MEDICO
    {
        public T_GENM_DOC_DISC_MEDICO() { }

        [DataMember]
        public string XID_DOC_DISC_MEDICO { get; set; }

        [DataMember]
        public string XID_DISCREPANCIA_MEDICO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string XFEC_EXTENSION { get; set; }

        [DataMember]
        public string XFECHA_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_DOCUMENTO_DISCREPANCIA { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

    }
}
