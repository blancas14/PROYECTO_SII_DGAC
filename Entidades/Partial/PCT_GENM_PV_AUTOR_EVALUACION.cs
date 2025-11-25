using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PV_AUTOR_EVALUACION
    {
        public T_GENM_PV_AUTOR_EVALUACION() 
        {
            L_MAE_PV_AREA_EVALUACION = new List<T_MAE_PV_AREA_EVALUACION>();
        }
        [DataMember]
        public string XID_PV_AUTOR_EVALUACION { get; set; }
        [DataMember]
        public string XID_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        public string AREA_EVALUACION { get; set; }
        [DataMember]
        public string LOGIN { get; set; }
        [DataMember]
        public string NOMBRE_EVALUADOR { get; set; }
        [DataMember]
        public string  XID_USUARIO { get; set; }
        [DataMember]
        public string COORDINACION { get; set; }
        [DataMember]
        public bool FLG_RESPONDIDO { get; set; }
        [DataMember]
        public string XID_HDERIVACION_PERMISO_AUT { get; set; }
        [DataMember]
        public bool FLG_APROBADO { get; set; }
        [DataMember]
        public string FOTO { get; set; }
        [DataMember]
        public List<T_MAE_PV_AREA_EVALUACION> L_MAE_PV_AREA_EVALUACION { get; set; }        
    }
}
