using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_INSPECTOR_DS
    {
        public T_MAE_TIPO_INSPECTOR_DS() { }
      
        [DataMember]
        public string XTIPO_INSPECTOR_DS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe Seleccionar la Coordinación Técnica")]
        public string XCOORDINACION_TECNICA { get; set; }


        [DataMember]
        [Display(Name = "Coordinación Técnica")]
        public string DESCOORDTEC { get; set; }

        
      

    }
}
