using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_MAE_ESTRUCTURA_SECCION_PVE
    {
        [DataMember]
        [Encryption("ID_ESTRUCTURA_SECCION_PVE")]
        public string XID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_PARTE_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_PARTE { get; set; }

        [DataMember]
        public List<T_MAE_ESTRUCTURA_PREGUNTA_PVE> List_Estructura_Pregunta_Pve { get; set; }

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
