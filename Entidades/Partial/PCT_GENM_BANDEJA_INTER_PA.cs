using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_BANDEJA_INTER_PA
    {
        [DataMember]
        public string XBANDEJA_INTER_PA { get; set; }
        [DataMember]
        public string XAERONAVE_PA { get; set; }
        [DataMember]
        public string XESTADO_BANDEJA_INTER_PA { get; set; }
        [DataMember]
        public string RAZON_SOCIAL { get; set; }
        [DataMember]
        public string ESTADO_BANDEJA { get; set; }
        [DataMember]
        public string MATRICULA { get; set; }
        public string DESCRIPCION_TIPO_AERONAVE { get; set; }
        public string DESCRIPCION_SOLICITUD { get; set; }
    }
}
