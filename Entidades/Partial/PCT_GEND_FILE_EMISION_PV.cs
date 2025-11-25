using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FILE_EMISION_PV
    {
        public T_GEND_FILE_EMISION_PV() { } //ANTIGUO CONTROLADOR Y PACKAGE
        [DataMember]
        public string XID_FILE_EMISION_PV { get; set; }
        [DataMember]
        public string XID_EMISION_PERMIS_VUELO_PV { get; set; }
        [DataMember]
        public string XID_TIPO_FILE_EMISION { get; set; }
    }
}
