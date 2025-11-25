using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_DISCREPANCIA_DS
    {
        public T_MAE_ESTADO_DISCREPANCIA_DS() { }

        [DataMember]
        public string XESTADO_DISCREPANCIA_DS { get; set; }
    }
}
