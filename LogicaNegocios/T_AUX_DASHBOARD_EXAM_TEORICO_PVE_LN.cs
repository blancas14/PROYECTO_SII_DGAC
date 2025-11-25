using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN
    {
        public List<T_MAE_ANO> prd_Select_Ano()
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Select_Ano();
        }

        public List<T_MAE_MES> prd_Select_Mes()
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Select_Mes();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_Select_Escuela()
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Select_Escuela();
        }

        public List<T_MAE_CATEGORIA_PVE> prd_Select_Categoria()
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Select_Categoria();
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_Resultado(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Search_Resultado(o_Aux_Dashboard_Exam_Teorico_Pve);
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_No_Examen(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Search_No_Examen(o_Aux_Dashboard_Exam_Teorico_Pve);
        }

        public T_AUX_RESULT_EXAM_TEORICO_PVE prd_Get_Total(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Get_Total(o_Aux_Dashboard_Exam_Teorico_Pve);
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_Escuela(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Search_Escuela(o_Aux_Dashboard_Exam_Teorico_Pve);
        }

        public List<T_AUX_RESULT_EXAM_TEORICO_PVE> prd_Search_Categoria(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Search_Categoria(o_Aux_Dashboard_Exam_Teorico_Pve);
        }

        public List<T_GENM_EXAMEN_TEORICO_PVE> prd_Search_Examen_Teorico(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve, int NumPag, int CantRegxPag)
        {
            return new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_DA().prd_Search_Examen_Teorico(o_Aux_Dashboard_Exam_Teorico_Pve, NumPag, CantRegxPag);
        }
    }
}
