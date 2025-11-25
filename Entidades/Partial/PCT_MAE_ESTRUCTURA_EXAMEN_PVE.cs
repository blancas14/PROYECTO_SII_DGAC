using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_MAE_ESTRUCTURA_EXAMEN_PVE
    {
        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_RATING_FORM_PVE { get; set; }

        [DataMember]
        public string XID_INTER_RATING_PVE { get; set; }

        [DataMember]
        public string MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public string AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public bool FLG_MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public bool FLG_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_PVE { get; set; }

        [DataMember]
        public string DESC_RATING_FORM_PVE { get; set; }

        [DataMember]
        public List<T_MAE_ESTRUCTURA_PARTE_PVE> List_Estructura_Parte_Pve { get; set; }
    }
}
