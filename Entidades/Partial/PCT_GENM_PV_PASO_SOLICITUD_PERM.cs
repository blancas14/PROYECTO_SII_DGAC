using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PV_PASO_SOLICITUD_PERM
    {
        public T_GENM_PV_PASO_SOLICITUD_PERM(){ }
        [DataMember]
        public string XID_PV_PASO_SOLICITUD_PERM { get; set; }
        [DataMember]
        public string XID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public string X_PASO { get; set; }       
        [DataMember]
        public string XID_PV_SITUACION_PERMISO { get; set; }
        [DataMember]
        public string COLOR_PASO { get; set; }
        [DataMember]
        public string DESC_PASO { get; set; }
        [DataMember]
        public string LOGIN { get; set; }       
        [DataMember]
        public string STR_FEC_REG { get; set; }
        [DataMember]
        public bool FLG_DERIVADO { get; set; } 
        [DataMember]
        public bool FLG_APROBADO { get; set; }
        [DataMember]
        public string COMENTARIOS_ADICIONALES { get; set; }
    }
}
