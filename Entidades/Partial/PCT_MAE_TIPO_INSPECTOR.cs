using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_MAE_TIPO_INSPECTOR
    {
        public T_MAE_TIPO_INSPECTOR()
        { }

        [DataMember]
        [Display(Name = "Tipo Inspector:")]
        public string XID_TIPO_INSPECTOR { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

    }
}
