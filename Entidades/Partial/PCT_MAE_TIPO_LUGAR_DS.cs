using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_LUGAR_DS
    {
        public T_MAE_TIPO_LUGAR_DS()
        { }

        [DataMember]
        [Display(Name = "Tipo Lugar:")]
        public string XTIPO_LUGAR_DS { get; set; }

    }
}
