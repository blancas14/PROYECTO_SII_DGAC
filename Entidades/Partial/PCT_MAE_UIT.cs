using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_UIT
    {
        public T_MAE_UIT()
        { }

        [DataMember]
        public string XID_UIT { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public string STR_ANIO { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string NOMBRE_ANIO { get; set; }

        [DataMember]
        [Display(Name = "Año de ejecución:")]
        public List<T_MAE_ANO> l_T_Mae_Anio { get; set; }
    }
}
