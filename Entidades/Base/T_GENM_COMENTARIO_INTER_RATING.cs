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
    public partial class T_GENM_COMENTARIO_INTER_RATING
    {
        [DataMember]
        public int ID_COMENTARIO_DIM_INTER { get; set; }
        [DataMember]
        public string ID_EVALUACION_COMLING_PVE { get; set; }
        [DataMember]
        public string ID_DIM_RATING_FORM  { get; set; }  
        [DataMember]
        public string ID_USUARIO_CALIFICADOR  { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; } 
    }
}
