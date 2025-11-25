using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AERONAVE_SUCESO_AEREO
    {
        [DataMember]
        public string XID_AERONAVE_SUCESO { get; set; }

        [DataMember]
        public string XID_SUCESO_AEREO { get; set; }
    }
}
