using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CURSO_ESPECIALIDAD
    {
        public T_GEND_CURSO_ESPECIALIDAD() { }

        [DataMember]
        public string XID_CURSO_ESPECIALIDAD { get; set; }

        [DataMember]
        public string XID_DPROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        [Display(Name="Condición")]
        public string XID_CONDICION_TEMA { get; set; }

        [DataMember]
        public string COLOR { get; set; }
        
    }
}
