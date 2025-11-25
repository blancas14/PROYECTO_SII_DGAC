using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_DISCREP_CRITICIDAD_DS
    {
        public T_MAE_DISCREP_CRITICIDAD_DS() { }

        [DataMember]
        public string XDISCREP_CRITICIDAD_DS { get; set; }
    }
}
