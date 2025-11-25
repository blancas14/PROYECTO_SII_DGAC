using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_NOTIFICACION_AVSEC_DSA
    {
        public T_GENM_NOTIFICACION_AVSEC_DSA() { }

        [DataMember]
        public string XID_NOTIFICACION_AVSEC_DSA { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> T_Genm_Giro { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Jurica { get; set; }

        [DataMember]
        [Display(Name = "Empresa:")]
        public List<string> XPERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Giro:")]
        public List<string> XGIRO { get; set; }

        [DataMember]
        public int FLG_EMPRESA { get; set; }
    }
}
