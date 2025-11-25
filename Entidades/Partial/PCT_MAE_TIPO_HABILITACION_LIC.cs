using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_HABILITACION_LIC
    {
        public T_MAE_TIPO_HABILITACION_LIC() { }

        [DataMember]
        public string XID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Evaluación")]
        public string XTIPO_EVALUACION { get; set; }
    }
}
