using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_DOCUMENTACION_RPAS
    {
        [DataMember]
        public int ID_ADJUNTO_RPAS { get; set; }
        [DataMember]
        public int ID_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public int ID_DOCUMENTACION { get; set; }
        [DataMember]
        public string DESC_FILE { get; set; }
        [DataMember]
        public string NOM_FILE { get; set; }
    }
}
