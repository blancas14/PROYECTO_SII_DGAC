using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GENM_OPERADOR_DRONES
    {
        public T_GENM_OPERADOR_DRONES()
        {}

        [DataMember]
        public string XID_OPERADOR_DRONES  { get; set; }
        [DataMember]
        public string XFECHA_ACREDITACION { get; set; }
        [DataMember]
        public string XTIPODOCUMENTO { get; set; }
        [DataMember]
        public string XID_NACIONALIDAD { get; set; }
        


    }
}
