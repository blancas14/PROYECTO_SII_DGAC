using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CAMBIO_HELICE_PA
    {
        public T_GENM_CAMBIO_HELICE_PA() { }

        [DataMember]
        public string XCAMBIOHELICEPA { get; set; }
        [DataMember]
        public string XAERONAVEPA { get; set; }
        [DataMember]
        public string XCONTREGISTRO { get; set; }
        [DataMember]
        public string XHELICESPA { get; set; }
        [DataMember]
        public string XFECHA_DOCUMENTO { get; set; }
        [DataMember]
        public string XFECHA_CAMBIO_HELICE { get; set; }
        [DataMember]
        public string XITEM { get; set; }
       

    }
}
