using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_DIMENSION_IDE
    {
        public T_MAE_DIMENSION_IDE()
        {
        }

        [DataMember]
        public string XID_DIMENSION_IDE { get; set; }

        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION_DIMENSION { get; set; }

    }
}
