using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EVALUACION_PVE
    {
        [DataMember]
        public string XID_EVALUACION_PVE { get; set; }
    }
}
