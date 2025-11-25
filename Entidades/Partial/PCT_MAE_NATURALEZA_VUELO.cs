using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_NATURALEZA_VUELO
    {
        public T_MAE_NATURALEZA_VUELO() { }

        [DataMember]
        public string XID_NATURALEZA_VUELO { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESC_NATURALEZA_VUELO { get; set; }
    }
}
