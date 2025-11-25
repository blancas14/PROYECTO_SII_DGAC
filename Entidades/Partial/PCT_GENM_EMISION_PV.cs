using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{

    public partial class T_GENM_EMISION_PV
    {
        public T_GENM_EMISION_PV() { }

        [DataMember]
        public string XID_EMISION_PV { get; set; }
        [DataMember]
        public string XID_PERMISO_VUELO { get; set; }
        [DataMember]
        [Display(Name="Año :")]
        [Required(ErrorMessage = "Debe seleccionar un año")]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XCONT_PERMISO { get; set; }
        
    }
}
