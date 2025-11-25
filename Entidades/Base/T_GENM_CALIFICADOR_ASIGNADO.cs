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
    public class T_GENM_CALIFICADOR_ASIGNADO
    {
        [DataMember]     
        public int ID_CALIFICACION_USUARIO { get; set; }
        [DataMember]
        public string ID_EVALUACION_COMLING_PVE { get; set; }
        [DataMember]
        public string ID_EVALUADOR_PVE { get; set; }
        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }
        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }
        [DataMember]
        public string DESC_TIPO_EVALUADOR_PVE { get; set; }
        [DataMember]
        public int ORDEN_ASIGNACION { get; set; }
        [DataMember]
        public string USUARIO_ASIGNADOR { get; set; }
        [DataMember]
        public string ESTADO { get; set; }
        [DataMember]
        public DateTime FECHA_ASIGNACION { get; set; }
        [DataMember]
        public DateTime FECHA_REGISTRO { get; set; }
    }
}
