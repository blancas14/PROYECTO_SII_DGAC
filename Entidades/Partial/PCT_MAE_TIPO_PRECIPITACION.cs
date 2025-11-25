using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_PRECIPITACION
    {
        public T_MAE_TIPO_PRECIPITACION() { }
        
        [DataMember]
        public string XID_TIPO_PRECIPITACION { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESC_TIPO_PRECIPITACION { get; set; }
    }
}
