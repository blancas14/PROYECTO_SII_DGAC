using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
   public partial class T_GENM_CALIFICACION_USUARIO
    {
        [DataMember]
        public string ID_EVALUACION_COMLING_PVE { get; set; }
        [DataMember]
        public string ID_USUARIO_CALIFICADOR { get; set; }
        [DataMember]
        public int ORDEN_ASIGNACION { get; set; }
        [DataMember]
        public string USUARIO_ASIGNADOR { get; set; }
        [DataMember]
        public string ESTADO { get; set; } = "ACTIVO";      

    }
}
