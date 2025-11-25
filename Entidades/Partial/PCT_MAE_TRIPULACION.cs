using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TRIPULACION
    {
        public T_MAE_TRIPULACION(){}

        [DataMember]
        public string XID_TRIPULACION { get; set; }

        [DataMember]
        public string XID_FUNCION { get; set; }

        [DataMember]
        [Display(Name="Tipo Función")]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string TIPO_FUNCION { get; set; }


    }
}
