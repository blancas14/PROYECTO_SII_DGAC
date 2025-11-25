using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_MEDICO
    {
        [DataMember]
        public string XID_MEDICO { get; set; }
        [DataMember]
        [Display(Name = "Especialidad")]
        public string XID_ESPECIALIDAD_MEDICO { get; set; }
        [DataMember]
        public string DESC_ESPECIALIDAD_MEDICO { get; set; }
    }
}
