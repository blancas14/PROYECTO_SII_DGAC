using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CAMBIO_MATRICULA_PA
    {
        public T_GENM_CAMBIO_MATRICULA_PA() 
        { 
        }

        [DataMember]
        public string XCAMBIO_MATRICULA_PA { get; set; }

        [DataMember]
        public string XAERONAVEPA { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }

        [DataMember]
        public string XDESCTIPOCAMBIO { get; set; }

        [DataMember]
        public string XDESCTIPOCAMBIOMATRI { get; set; }

        [DataMember]
        public string XDESMODALIDAD { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public string XFECHA_VIGENCIA { get; set; }

        [DataMember]
        public string XTIPOCAMBIOPA { get; set; }

        [DataMember]
        public string XTIPOCAMBIOMATRICULAPA { get; set; }
        
    }
}
