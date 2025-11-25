using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_HELIP_PER_JURID
    {
        public T_GEND_HELIP_PER_JURID() { }

        [DataMember]
        public string XID_HELIP_PER_JURID { get; set; }

        [DataMember]
        [Display(Name = "Aeródromo")]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Razón Social")]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public string OACI { get; set; }

        [DataMember]
        public string RUC { get; set; }
    }
}
