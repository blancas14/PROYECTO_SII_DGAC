using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONSULTA_LN
    {
        public string prd_select_global_name()
        {
            return new T_GENM_CONSULTA_DA().prd_select_global_name();
        }

        public List<string> prd_select_object_type()
        {
            return new T_GENM_CONSULTA_DA().prd_select_object_type();
        }

        public List<T_GENM_USER_OBJECT> prd_search_user_object(string OBJECT_TYPE, string OBJECT_NAME)
        {
            return new T_GENM_CONSULTA_DA().prd_search_user_object(OBJECT_TYPE, OBJECT_NAME);
        }

        public DataTable prd_get_resultado_consulta(string CONSULTA, bool FLG_CONSULTA_COMPLETA)
        {
            return new T_GENM_CONSULTA_DA().prd_get_resultado_consulta(CONSULTA, FLG_CONSULTA_COMPLETA);
        }

        public DataTable prd_search_column_object(string OBJECT_NAME)
        {
            return new T_GENM_CONSULTA_DA().prd_search_column_object(OBJECT_NAME);
        }

        public DataTable prd_get_script_object(string OBJECT_NAME, string OBJECT_TYPE)
        {
            return new T_GENM_CONSULTA_DA().prd_get_script_object(OBJECT_NAME, OBJECT_TYPE);
        }

        public DataTable prd_search_data_object(string OBJECT_NAME, int PAGE_NUMBER, int PAGE_SIZE)
        {
            return new T_GENM_CONSULTA_DA().prd_search_data_object(OBJECT_NAME, PAGE_NUMBER, PAGE_SIZE);
        }

        public DataTable prd_data_dictionary_object(string OBJECT_NAME)
        {
            return new T_GENM_CONSULTA_DA().prd_data_dictionary_object(OBJECT_NAME);
        }
    }
}
