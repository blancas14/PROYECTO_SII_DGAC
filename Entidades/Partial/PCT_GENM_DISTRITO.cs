using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DISTRITO
    {
        public T_GENM_DISTRITO() { }

        [DataMember]
        public string XPROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "Distrito:")]
        public string XDISTRITO { get; set; }

        [DataMember]
        public string XID_CDISTRITO { get; set; }
    }
}
