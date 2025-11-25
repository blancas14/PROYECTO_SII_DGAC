using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CARGO
    {
        public T_GENM_CARGO() { }

        [DataMember]
        [Display(Name = "Cargo:")]
        public string XCARGO { get; set; }
    }
}
