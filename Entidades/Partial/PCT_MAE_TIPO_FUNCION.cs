using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
     public partial class  T_MAE_TIPO_FUNCION
    {
         public T_MAE_TIPO_FUNCION()
        { }

        [DataMember]
        [Display(Name = "Tipo de Funcion:")]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        [Display(Name = "Funcion:")]
        public string XID_FUNCION { get; set; }

        [DataMember]
        public string DESCRIPCION_FUNCION { get; set; }
    }
}
