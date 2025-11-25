using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_UNIDAD_ACCION
    {
        public T_MAE_UNIDAD_ACCION()
        { }

        [DataMember]
        public string XID_UNIDAD_ACCION { get; set; }

        [DataMember]
        public string XID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public string XID_ESTADO_INFRACCION { get; set; }

        [DataMember]
        public string DESC_ESTADO { get; set; }

        [DataMember]
        public string COLOR { get; set; }
    }
}
