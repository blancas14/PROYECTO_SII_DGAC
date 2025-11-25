using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_VIGILANCIA_RBS_LN
    {
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_rbs()
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_listar_empresa_rbs();
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_listar_ct_rbs()
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_listar_ct_rbs();
        }
        public List<T_GENM_VIGILANCIA_RBS> prd_pag_vigilancia_rbs(int Id_CT, int Id_Persona_Juridica, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_pag_vigilancia_rbs(Id_CT, Id_Persona_Juridica, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public Dictionary<string, object> prd_inserta_rbs(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_inserta_rbs(o_RBS);
        }
        public Dictionary<string, object> prd_update_rbs(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_update_rbs(o_RBS);
        }
        public T_GENM_VIGILANCIA_RBS prd_get_datos_rbs(string Index)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_get_datos_rbs(Index);
        }

        public T_GENM_VIGILANCIA_RBS prd_get_cumplimiento_lv(string Index)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_get_cumplimiento_lv(Index);
        }

        public bool prd_update_tipo_result_rbs(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_update_tipo_result_rbs(o_RBS);
        }

        public T_GENM_VIGILANCIA_RBS prd_get_resultado_sms(string Index)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_get_resultado_sms(Index);
        }

        public bool prd_update_resultado_sms(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_update_resultado_sms(o_RBS);
        }
        public T_GENM_VIGILANCIA_RBS prd_grafico_constantacion_rbs(string Index)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_grafico_constantacion_rbs(Index);
        }
        public T_GENM_VIGILANCIA_RBS prd_grafico_general_rbs(T_GENM_VIGILANCIA_RBS objData)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_grafico_general_rbs(objData);
        }
        public T_GENM_VIGILANCIA_RBS prd_get_filtro_rbs(int Id_Giro)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_get_filtro_rbs(Id_Giro);
        }
        public Dictionary<string, object> prd_insertar_programa_base_oma(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            return new T_GENM_VIGILANCIA_RBS_DA().prd_insertar_programa_base_oma(o_RBS);
        }
    }
}
