using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PASO_PERMISO_AUT
    {
        public T_GENM_PASO_PERMISO_AUT()
        {
        }

        [DataMember]
        public string X_PASO { get; set; }
        [DataMember]
        public string COLOR_PASO { get; set; }
        [DataMember]
        public string DESC_PASO { get; set; }
        [DataMember]
        public string LOGIN { get; set; }
        [DataMember]
        public string XID_PASO_PERMISO_AUT { get; set; }
        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }
        [DataMember]
        public string XID_SITUACION_PERMISO_AUT { get; set; }
        [DataMember]
        public string STR_FEC_REG { get; set; }
        [DataMember]
        public bool FLG_DERIVADO { get; set; }
        [DataMember]
        public string XCONT_PERMISO { get; set; }
        [DataMember]
        public bool FLG_APROBADO { get; set; }
    }
}
