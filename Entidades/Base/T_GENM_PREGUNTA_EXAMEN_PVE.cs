using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PREGUNTA_EXAMEN_PVE
    {
        [DataMember]
        public int ID_PREGUNTA_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_ESTRUCTURA_PREGUNTA { get; set; }

        [DataMember]
        public string ENUNCIADO { get; set; }

        [DataMember]
        public string URL_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}