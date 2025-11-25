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
    public partial class T_GENM_RPT_RESULT_APTO_MEDICO
    {
        [DataMember]
        public string XID_RPT_RESULT_APTO_MEDICO { get; set; }
    }
}
