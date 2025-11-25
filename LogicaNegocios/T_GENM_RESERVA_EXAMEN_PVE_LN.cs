using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_RESERVA_EXAMEN_PVE_LN
    {
        public List<T_GENM_RESERVA_EXAMEN_PVE> prd_Search_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE p_Genm_Reserva_Examen_Pve, string StartDate, string EndDate)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Search_Reserva_Examen_Pve(p_Genm_Reserva_Examen_Pve, StartDate, EndDate);
        }

        public T_GENM_RESERVA_EXAMEN_PVE prd_Get_Reserva_Examen_Pve(string XID_RESERVA_EXAMEN_PVE)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Get_Reserva_Examen_Pve(XID_RESERVA_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Insert_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Insert_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);
        }

        public Dictionary<string, object> prd_Update_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Update_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);
        }

        public Dictionary<string, object> prd_Cancel_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Cancel_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);
        }

        public List<T_GENM_USUARIO_PVE> prd_Select_Usuario_Pve(string NOMBRE_COMPLETO, int ID_TIPO_EXAMEN_PVE)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Select_Usuario_Pve(NOMBRE_COMPLETO, ID_TIPO_EXAMEN_PVE);
        }

        public List<string> prd_Select_Programacion_Examen_Pve(string StartDate, string EndDate, int ID_TIPO_EXAMEN_PVE)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Select_Programacion_Examen_Pve(StartDate, EndDate, ID_TIPO_EXAMEN_PVE);
        }

        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Select_Cupo_Examen_Pve(string XFECHA_EVALUACION, string XID_EVALUACION_PVE, int ID_TIPO_EXAMEN_PVE)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Select_Cupo_Examen_Pve(XFECHA_EVALUACION, XID_EVALUACION_PVE, ID_TIPO_EXAMEN_PVE);
        }

        public List<T_GENM_RESERVA_EXAMEN_PVE> prd_Select_Reserva_Examen_Pve(string XFECHA_EVALUACION, int ID_TIPO_EXAMEN_PVE)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Select_Reserva_Examen_Pve(XFECHA_EVALUACION, ID_TIPO_EXAMEN_PVE);
        }

        public Dictionary<string, object> prd_Cancel_All_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Cancel_All_Reserva_Examen_Pve(o_Genm_Reserva_Examen_Pve);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_Select_CIAC_AOC()
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Select_CIAC_AOC();
        }

        public List<T_GEND_EXAMEN_TIPO_LICENCIA> prd_Select_Examen_Tipo_Licencia(string XID_EVALUACION_PVE, int ID_TIPO_EXAMEN_PVE)
        {
            return new T_GENM_RESERVA_EXAMEN_PVE_DA().prd_Select_Examen_Tipo_Licencia(XID_EVALUACION_PVE, ID_TIPO_EXAMEN_PVE);
        }
    }
}
