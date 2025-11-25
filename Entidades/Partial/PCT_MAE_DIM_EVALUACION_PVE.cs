using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_MAE_DIM_EVALUACION_PVE
    {
        [DataMember]
        [Encryption("ID_DIM_EVALUACION_PVE")]
        public string XID_DIM_EVALUACION_PVE { get; set; }
    }
}
