using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CORRECCION_PA
    {
        public T_GENM_CORRECCION_PA()
        {
        }

        [DataMember]
        public string XCORRECCIONPA { get; set; }

        [DataMember]
        public string XAERONAVEPA { get; set; }

        [DataMember]
        public string XINSPECTOR { get; set; }

        [DataMember]
        public string XDIVCORRECCIONPA { get; set; }

        [DataMember]
        public string DETDIV { get; set; }
    }
}
