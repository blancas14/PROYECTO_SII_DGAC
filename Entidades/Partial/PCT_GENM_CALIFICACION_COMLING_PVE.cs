using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CALIFICACION_COMLING_PVE
    {
        [DataMember]
        public string ID_EVALUACION_COMLING_PVE { get; set; }

       
        [DataMember]
        public string ID_ESTRUCTURA_EXAMEN_PVE { get; set; }
       
       [DataMember]
       public string ID_VERSION_EXAMEN_PVE { get; set; }
        [DataMember]
        public string XID_RATING_FORM_PVE { get; set; }
        [DataMember]
        public bool FUE_ASIGNADO { get; set; }
        [DataMember]
        public bool PUEDE_ASIGNARSE { get; set; }

        public List<T_GENM_CALIFICADOR_ASIGNADO> USUARIOS_ASIGNADOS  { get; set; }
        /*
    [DataMember]
    public bool FLG_REVISADO { get; set; }

    [DataMember]
    public int ID_USUARIO_REG { get; set; }

    [DataMember]
    public string FEC_REG { get; set; }

    [DataMember]
    public int ID_USUARIO_ACT { get; set; }

    [DataMember]
    public string FEC_ACT { get; set; }*/
    }
}
