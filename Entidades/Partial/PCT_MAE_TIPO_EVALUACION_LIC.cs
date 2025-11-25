using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_EVALUACION_LIC
    {
        public T_MAE_TIPO_EVALUACION_LIC() { }

        [DataMember]
        public string XID_TIPO_EVALUACION_LIC { get; set; }

        [DataMember]
        public string XFLG_PRORROGA { get; set; }

        public int ID_OLD_LIC { get; set; }
    }
}
