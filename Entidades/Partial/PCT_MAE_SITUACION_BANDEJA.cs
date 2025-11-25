using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_SITUACION_BANDEJA
    {
        public T_MAE_SITUACION_BANDEJA()
        {

        }

        [DataMember]
        public string XSITUACIONBANDEJA { get; set; }
    }
}
