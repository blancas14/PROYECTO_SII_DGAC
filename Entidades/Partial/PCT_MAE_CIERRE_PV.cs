using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_MAE_CIERRE_PV
    {
        public T_MAE_CIERRE_PV() { }

        [DataMember]
        public string XID_CIERRE_PV { get; set; }

        [DataMember]
        [Display(Name = "Año")]
        public int ID_ANO { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_MAE_ANO { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_MAE_MES { get; set; }

    }
}
