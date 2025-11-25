using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GENM_PROVINCIA
    {
        public T_GENM_PROVINCIA() { }

        [DataMember]
        [Display(Name = "Provincia:")]
        public string XPROVINCIA { get; set; }

        [DataMember]
        public string XDEPARTAMENTO { get; set; }

        [DataMember]
        public string XID_CPROVINCIA { get; set; }

    }
}
