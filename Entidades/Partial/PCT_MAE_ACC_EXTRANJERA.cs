using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ACC_EXTRANJERA
    {
        [DataMember]
        public string XID_ACC_EXTRANJERA { get; set; }
    }
}
