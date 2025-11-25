using Entidades.Helpers;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_MAE_ESTRUCTURA_PARTE_PVE 
    {
        [DataMember]
        [Encryption("ID_ESTRUCTURA_PARTE_PVE")]
        public string XID_ESTRUCTURA_PARTE_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public List<T_MAE_ESTRUCTURA_SECCION_PVE> List_Estructura_Seccion_Pve { get; set; }

        [DataMember]
        public bool FLG_MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public bool FLG_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_PVE { get; set; }

        [DataMember]
        public string MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public string AUDIO_ENUNCIADO { get; set; }
    }
}
