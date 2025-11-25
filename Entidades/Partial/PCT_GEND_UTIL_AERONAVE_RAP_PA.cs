using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_UTIL_AERONAVE_RAP_PA
    {

        public T_GEND_UTIL_AERONAVE_RAP_PA() { }

        [DataMember]
        public string XUTIL_AERONAVE_RAP_PA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el Tipo de Rap")]
        public string XRAP { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Rap")]
        public string XDESRAP { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Parque Aereo")]
        public string XDESTIPOPA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar el Tipo de Parque Aereo")]
        public string XID_TIPO_PARQUE_AEREO { get; set; }
        
       
    }
}
