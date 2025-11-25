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
    public partial class T_GEND_ITEM_INSP_LISTA_DSA
    {
        [DataMember]
        public int ID_ITEM_INSP_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_RESULTADO_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_CONTENIDO_LISTA_DSA { get; set; }

        [DataMember]
        public int ID_RAP_LISTA_DSA { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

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

        [DataMember]
        public string OBS_LOGRO { get; set; }

        [DataMember]
        public string P_PRESENTE { get; set; }

        [DataMember]
        public string P_ADECUADO { get; set; }

        [DataMember]
        public string P_OPERATIVO { get; set; }

        [DataMember]
        public string P_EFICAZ { get; set; }

        [DataMember]
        public string P_NINGUNO { get; set; }

        [DataMember]
        public string PESO { get; set; }

        [DataMember]
        public string PUNTOS { get; set; }

        [DataMember]
        public int ID_TIPO_ORIENTACION_LV { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO_02 { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO_03 { get; set; }

        [DataMember]
        public int ID_TIPO_CUMPLIMIENTO_04 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_01 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_02 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_03 { get; set; }

        [DataMember]
        public string DESC_UMBRAL_04 { get; set; }

        [DataMember]
        public int ID_ORI_PEL_IDR { get; set; }
    }
}
