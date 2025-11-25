using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_SANCION
    {
        public T_MAE_TIPO_SANCION()
        {}

        [DataMember]
        [Display(Name = "Tipo Sancion:")]
        public string XID_TIPO_SANCION { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string FLG_DETALLE { get; set; }

    }
}
