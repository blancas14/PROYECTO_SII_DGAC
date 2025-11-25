using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CAMBIO_MOTOR_PA
    {
        public T_GENM_CAMBIO_MOTOR_PA() { }

        [DataMember]
        public string XCAMBIO_MOTOR_PA { get; set; }
        [DataMember]
        public string XAERONAVE_PA { get; set; }      
        [DataMember]
        public string XMOTOR_AERONAVE_PA { get; set; }    
        [DataMember]
        public string XFECHA_CAMBIO_MOTOR { get; set; }
        [DataMember]
        public string XFECHA_DOCUMENTO { get; set; }
        [DataMember]
        public string XCONTREGISTRO { get; set; }
        [DataMember]
        public string XITEM { get; set; }
        
    }
}
