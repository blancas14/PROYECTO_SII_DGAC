using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_FAP_LN
    {
        public Dictionary<string, object> prd_inserta_fap(T_GENM_FAP o_TGENM_FAP)
        {
            return new T_GENM_FAP_DA().prd_inserta_fap(o_TGENM_FAP);
        }
        public Dictionary<string, object> prd_actualiza_fap(T_GENM_FAP o_TGENM_FAP)
        {
            return new T_GENM_FAP_DA().prd_actualiza_fap(o_TGENM_FAP);
        }
        public List<T_GENM_FAP> prd_sel_pag_fap(string local_medico, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_FAP_DA().prd_sel_pag_fap(local_medico, NumPag, CantRegxPag);
        }
        public StringBuilder prd_sel_procesados_eval_medica(T_GENM_FAP o_TGENM_FAP)
        {
            return new T_GENM_FAP_DA().prd_sel_procesados_eval_medica(o_TGENM_FAP);
        }
        public List<T_GENM_USUARIO> prd_mail_eval_medico()
        {
            return new T_GENM_FAP_DA().prd_mail_eval_medico();
        }
        public StringBuilder prd_mail_evaluacion_medica(T_GENM_FAP o_TGENM_FAP, string nombreLocal)
        {
            return new T_GENM_FAP_DA().prd_mail_evaluacion_medica(o_TGENM_FAP, nombreLocal);
        }

        public List<T_GENM_CONTACTO> prd_lista_contacto_emp(string XID_RES_EVAL_EXAMEN)
        {
            return new T_GENM_FAP_DA().prd_lista_contacto_emp(XID_RES_EVAL_EXAMEN);
        }

        // 06-08-2019
        public StringBuilder prd_mail_evaluacion_medica_no_apto(string XCODIGO, string nombreLocal)
        {
            return new T_GENM_FAP_DA().prd_mail_evaluacion_medica_no_apto(XCODIGO, nombreLocal);
        }
    }
}
