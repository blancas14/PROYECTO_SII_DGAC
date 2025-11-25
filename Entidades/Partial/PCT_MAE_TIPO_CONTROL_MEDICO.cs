using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_MAE_TIPO_CONTROL_MEDICO
    {
        [DataMember]
        [Display(Name = "Control:")]
        public string XID_TIPO_CONTROL_MEDICO { get; set; }
    }
}
