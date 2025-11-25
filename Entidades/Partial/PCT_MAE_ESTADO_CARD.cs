using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ESTADO_CARD
    {
        public T_MAE_ESTADO_CARD() { }

        [DataMember]
        public string XID_ESTADO_CARD { get; set; }
    }
}
