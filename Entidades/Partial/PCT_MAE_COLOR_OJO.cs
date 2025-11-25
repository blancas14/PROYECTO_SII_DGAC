using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_COLOR_OJO
    {
        public T_MAE_COLOR_OJO()
        { }

        [DataMember]
        [Display(Name = "Color Ojos:")]
        public string XID_COLOR_OJO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
