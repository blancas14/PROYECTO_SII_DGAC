using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_INFRACCION
    {
        public T_MAE_ESTADO_INFRACCION()
        { }

        [DataMember]
        [Display(Name = "Estado Infraccion")]
        public string XID_ESTADO_INFRACCION { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
