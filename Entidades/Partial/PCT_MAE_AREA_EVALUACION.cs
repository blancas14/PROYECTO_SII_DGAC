using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_AREA_EVALUACION
    {
        public T_MAE_AREA_EVALUACION()
        { }

        [DataMember]
        [Display(Name = "Area Evaluacion:")]
        public string XID_AREA_EVALUACION { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
