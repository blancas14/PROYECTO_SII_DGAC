using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PAIS
    {
        public T_GENM_PAIS() { }

        [DataMember]
        [Display(Name = "País:")]
        public string XPAIS { get; set; }

        [DataMember]
        [Display(Name = "País Origen:")]
        public string XPAIS_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "País Origen:")]
        public string XID_CPAIS { get; set; }
    }
}
