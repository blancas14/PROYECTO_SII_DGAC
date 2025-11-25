using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SOLICITUD_AERONAVE_PA
    {
        public T_GENM_SOLICITUD_AERONAVE_PA() { }

        [DataMember]
        public string XSOLICITUD_AERONAVE_PA { get; set; }
    }
}
