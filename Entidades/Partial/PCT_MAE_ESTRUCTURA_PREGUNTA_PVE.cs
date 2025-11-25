using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_MAE_ESTRUCTURA_PREGUNTA_PVE
    {
        [DataMember]
        [Encryption("ID_ESTRUCTURA_PREGUNTA_PVE")]
        public string XID_ESTRUCTURA_PREGUNTA_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public string DESC_FORMATO_PREGUNTA { get; set; }
        [DataMember]
        public bool IS_CALIFICABLE { get; set; }
    }
}
