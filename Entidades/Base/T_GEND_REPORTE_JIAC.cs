using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_REPORTE_JIAC : BEPaginacion
    {
        [DataMember]
        public int ID_INFRACCION { get; set; }

        [DataMember]
        public int ID_DETALLE_INFRAC { get; set; }

        [DataMember]
        public int ID_DISPOSICION_INFRAC { get; set; }
    }
}
