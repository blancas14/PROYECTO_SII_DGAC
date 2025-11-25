using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_NIVEL_EDUCATIVO
    {
        public T_MAE_NIVEL_EDUCATIVO()
        { }

        [DataMember]
        [Display(Name = "Nivel Educativo:")]
        public string XID_NIVEL_EDUCATIVO { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
