using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RES_EVAL_EXAMEN_LN
    {
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_sinasoc(string numerodocumento)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_pag_eval_med_sinasoc(numerodocumento);
        }
        public T_GENM_RES_EVAL_EXAMEN prd_sel_nombre_paciente(string numerodocumento)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_nombre_paciente(numerodocumento);
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_rechazada(string numerodocumento)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_pag_eval_med_rechazada(numerodocumento);
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_asociada(string numerodocumento)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_pag_eval_med_asociada(numerodocumento);
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_asoc_det(string numerolicencia)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_pag_eval_med_asoc_det(numerolicencia);
        }
        public Dictionary<string, object> prd_rechaza_eval_medica(T_GENM_RES_EVAL_EXAMEN o_TGENMRESEVALEXAMEN_DISCREPANCIA)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_rechaza_eval_medica(o_TGENMRESEVALEXAMEN_DISCREPANCIA);
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_aso_lic(string objNumeroDoc, string objTipoLicencia)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_pag_eval_med_aso_lic(objNumeroDoc, objTipoLicencia);
        }
        public Dictionary<string, object> prd_insert_res_eval_exam(T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_insert_res_eval_exam(o_T_GENM_RES_EVAL_EXAMEN);
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_evaluacion_medica(string txtPaciente, int NumPag = 1, int CantRegxPag = 3)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_pag_evaluacion_medica(txtPaciente, NumPag, CantRegxPag);
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_aso_lic(string objNumeroDoc, string objTipoLicencia)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_pag_eval_aso_lic(objNumeroDoc, objTipoLicencia);
        }
        public StringBuilder prd_mail_eval_medica_rechazada(string ID_RES_EVAL_EXAMEN)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_mail_eval_medica_rechazada(ID_RES_EVAL_EXAMEN);
        }

        public T_GENM_RES_EVAL_EXAMEN prd_detalle_res_eval_examen(int ID_PERSONA_JURIDICA)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_detalle_res_eval_examen(ID_PERSONA_JURIDICA);
        }

        public List<T_GENM_PACIENTE> prd_pacientes_evaluados(T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN, int page, int pageSize)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_pacientes_evaluados(o_GENM_RES_EVAL_EXAMEN, page, pageSize);
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_consulta_evaluacion(T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_consulta_evaluacion(o_GENM_RES_EVAL_EXAMEN);
        }

        public List<T_GENM_RESULTADO_EXAMEN> prd_consulta_examen(int ID_LOCAL_MEDICO, string EVAL_NRO_FICHA, string FLG_EVALUACION)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_consulta_examen(ID_LOCAL_MEDICO, EVAL_NRO_FICHA, FLG_EVALUACION);
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_apto_pandemia(string objNumeroDoc)
        {
            return new T_GENM_RES_EVAL_EXAMEN_DA().prd_sel_apto_pandemia(objNumeroDoc);
        }
    }
}
