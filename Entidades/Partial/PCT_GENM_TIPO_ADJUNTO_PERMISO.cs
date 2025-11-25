using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TIPO_ADJUNTO_PERMISO
    {
        public T_GENM_TIPO_ADJUNTO_PERMISO() { }

        [DataMember]
        public string XID_TIPO_ADJUNTO_PERMISO { get; set; }
        [DataMember]
        public string XID_PERMISO_AMBITO { get; set; }
        [DataMember]
        public string XID_TIPO_PERMISO_AUT { get; set; }
        [DataMember]
        public string XID_TIPO_ADJUNTO_AUT { get; set; }
        [DataMember]
        public int ID_TIPO_ADJUNTO_AUT { get; set; }
        [DataMember]
        public string DESC_DOCUMENTO { get; set; }
        [DataMember]
        public bool FLG_CHECK { get; set; }
    }
}
