using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_VIGILANCIA_RBS
    {
        public T_GENM_VIGILANCIA_RBS() { }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }


        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }


        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }


        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }
        

        [DataMember]
        public string XID_INSPECTOR { get; set; }

        [DataMember]
        public List<string> l_ID_INSPECTOR_OTRO { get; set; }

        [DataMember]
        public string XID_INSPECTOR_OTRO { get; set; }


        [DataMember]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DESC_GIRO { get; set; }

        [DataMember]
        public string NUMERO_GENERADO { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public bool FLG_CT { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_Genm_Giro { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> l_T_Genm_Coordinacion_Tecnica { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_Genm_Inspector { get; set; }

        [DataMember]
        public List<T_GENM_INSPECTOR> l_T_Genm_Inspector_Otro { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_01 { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_02 { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_03 { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_NA { get; set; }

        [DataMember]
        public int TOTAL_PREGUNTA_NIVEL { get; set; }

        [DataMember]
        public string PUNTAJE_TOTAL { get; set; }

        [DataMember]
        public int NUM_CATEGORIA { get; set; }

        [DataMember]
        public int PUNTAJE_TOTAL_IDE { get; set; }

        [DataMember]
        public string CATEGORIA_IDE { get; set; }

        [DataMember]
        public List<T_GENM_RESULT_IMPL_IDR_RBS> l_T_Genm_Result_Impl_Idr_RBS { get; set; }

        [DataMember]
        public List<T_GENM_RESULT_EST_REQ_RBS> l_T_Genm_Result_Est_Req_RBS { get; set; }

        [DataMember]
        public List<T_MAE_RESULTADO_LISTA_DSA> l_T_Mae_Resultado_Lista_DSA { get; set; }

        [DataMember]
        public List<T_MAE_ESTADO_RBS> l_T_Mae_Estado_RBS { get; set; }

        [DataMember]
        public List<T_GEND_LISTA_TIPO_ORI_SMS> l_T_Gend_Lista_Tipo_Ori_SMS { get; set; }

        [DataMember]
        public T_GENM_RESULT_SMS_RBS o_T_Genm_Result_SMS_RBS { get; set; }

        [DataMember]
        public List<T_GENM_PELIGRO_RBS> l_T_GENM_PELIGRO_RBS { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_PELIGRO_RBS> l_T_MAE_TIPO_PELIGRO_RBS { get; set; }

        [DataMember]
        public string CONDICION { get; set; }

        [DataMember]
        public string CONDICION_PORCENTUAL { get; set; }

        [DataMember]
        public string XID_ANOS { get; set; }

        [DataMember]
        public string XID_EMPRESAS { get; set; }

        [DataMember]
        public string XID_ESTADO_RBS { get; set; }

        [DataMember]
        public string XID_PELIGRO_RBS { get; set; }

        [DataMember]
        public string XID_TIPO_PELIGRO_RBS { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

    }
}
