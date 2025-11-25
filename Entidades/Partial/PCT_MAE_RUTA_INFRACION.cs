using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_RUTA_INFRACCION
    {
        public T_MAE_RUTA_INFRACCION()
        { }

        [DataMember]
        [Display(Name = "Ruta Infraccion")]
        public string XID_RUTA_INFRACCION { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
