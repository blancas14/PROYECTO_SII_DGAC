using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_MAE_SUBDIMENSION_IDE
    {
        public T_MAE_SUBDIMENSION_IDE()
        {
        }

        [DataMember]
        public string XID_SUBDIMENSION_IDE { get; set; }

        [DataMember]
        [Display(Name = "DESCRIPCION")]
        public string DESCRIPCION_SUBDIMENSION { get; set; }
    }
}
