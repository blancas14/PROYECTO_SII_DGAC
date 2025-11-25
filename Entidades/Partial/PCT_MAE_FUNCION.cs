using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_FUNCION
    {
        public T_MAE_FUNCION()
        { }

        [DataMember]
        [Display(Name = "Función:")]
        public string XID_FUNCION { get; set; }
        
    }
}
