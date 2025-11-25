using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_LICENCIA
    {
        public T_MAE_TIPO_LICENCIA() { }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string DESCRIPCION_TIPO_FUNCION { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Función")]
        public string XTIPO_FUNCION { get; set; }
        
        [DataMember]
        [Display(Name = "Tipo de Evaluación")]
        public string XTIPO_EVALUACION { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Restricción")]
        public string XTIPO_RESTRICCION { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Habilitación")]
        public string XTIPO_HABILITACION { get; set; }
    }
}
