using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CENTRO_MEDICO_AUTORIZADO_LN
    {
        public bool prd_validando_tablas(string NOMBRE_TABLA, string NOMBRE_CAMPO, string VALOR)
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_validando_tablas(NOMBRE_TABLA, NOMBRE_CAMPO, VALOR);
        }
        public int prd_valida_fech_medico(string XIDMEDICOEVAL, string FECHAMEDEVAL)
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_valida_fech_medico(XIDMEDICOEVAL, FECHAMEDEVAL);
        }
        public Dictionary<string, object> prd_insert_tmp_eval_med(T_GENM_CENTRO_MEDICO_AUTORIZADO o_T_GENM_CENTRO_MEDICO_AUTORIZADO)
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_insert_tmp_eval_med(o_T_GENM_CENTRO_MEDICO_AUTORIZADO);
        }
        public bool prd_valida_eval_existe(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string PAC_ALEACTORIO)
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_valida_eval_existe(EVAL_NRO_FICHA, ID_LOCAL_MEDICO, FLG_EVALUACION, PAC_ALEACTORIO);
        }
        public bool prd_valida_eval_existe_one(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string PAC_ALEACTORIO)
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_valida_eval_existe_one(EVAL_NRO_FICHA, ID_LOCAL_MEDICO, FLG_EVALUACION, PAC_ALEACTORIO);
        }
        public bool prd_valida_examen_existe(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO, string FLG_EVALUACION, string COD_EXAM, string PAC_ALEACTORIO)
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_valida_examen_existe(EVAL_NRO_FICHA, ID_LOCAL_MEDICO, FLG_EVALUACION, COD_EXAM, PAC_ALEACTORIO);
        }
        public string prd_aleatorio_eval_medica()
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_aleatorio_eval_medica();
        }
        public int prd_asoc_licencia_existe(int EVAL_NRO_FICHA, int ID_LOCAL_MEDICO)
        {
            return new T_GENM_CENTRO_MEDICO_AUTORIZADO_DA().prd_asoc_licencia_existe(EVAL_NRO_FICHA, ID_LOCAL_MEDICO);
        }
    }
}
