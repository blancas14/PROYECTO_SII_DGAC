using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_MAE_CURSO
    {
        public T_MAE_CURSO() { }

        [DataMember]
        public string XID_CURSO { get; set; }
    }
}
