using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_MAE_TIPO_CLASE
    {
        [DataMember]
        [Display(Name = "Clase:")]
        public string XID_TIPO_CLASE { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
