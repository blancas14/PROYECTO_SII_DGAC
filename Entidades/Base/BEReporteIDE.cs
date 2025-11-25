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
    public class BEReporteIDE
    {
        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_TIPO_CHEQUEO { get; set; }

        [DataMember]
        public int ID_TIPO_EVALUACION { get; set; }

        [DataMember]
        public int ID_ESTADO_EVALUACION_IDE { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_INSTRUCTOR { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public string DESC_COLOR_ANO { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_TIPO_CHEQUEO { get; set; }

        [DataMember]
        public string DESC_TIPO_EVALUACION { get; set; }

        [DataMember]
        public string DESC_MODELO { get; set; }

        [DataMember]
        public string DESC_ESTADO_EVALUACION { get; set; }

        [DataMember]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public string NOMBRE_INSTRUCTOR { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_CHEQUEO> l_T_Mae_Tipo_Chequeo { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_EVALUACION> l_T_Mae_Tipo_Evaluacion { get; set; }

        [DataMember]
        public List<string> l_T_Modelo_Aeronave { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_EVALUACION_IDE> l_T_Mae_Estado_Evaluacion { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_Genm_Inspector { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_NATURAL> l_T_Genm_Instructor { get; set; }

        [DataMember]
        public List<BEReporteIDE> l_T_Genm_Ide { get; set; }

        [DataMember]
        public List<string> l_T_Desc_Anio { get; set; }

        [DataMember]
        public string TOTAL_ANO { get; set; }

        [DataMember]
        public string TOTAL_MES { get; set; }

        [DataMember]
        public string TOTAL_MODELO { get; set; }

        [DataMember]
        public string AGRUPAR_ANIO_CHEQUEO { get; set; }
    }

}
