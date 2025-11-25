using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_MARCADOR_ASISTENCIA_LN
    {
        public List<T_MAE_MARCADOR_ASISTENCIA> prd_Search_Marcador_Asistencia(T_MAE_MARCADOR_ASISTENCIA p_Mae_Marcador_Asistencia, int NumPag, int CantRegxPag)
        {
            return new T_MAE_MARCADOR_ASISTENCIA_DA().prd_Search_Marcador_Asistencia(p_Mae_Marcador_Asistencia, NumPag, CantRegxPag);
        }

        public T_MAE_MARCADOR_ASISTENCIA prd_Get_Marcador_Asistencia(string XID_MARCADOR_ASISTENCIA)
        {
            return new T_MAE_MARCADOR_ASISTENCIA_DA().prd_Get_Marcador_Asistencia(XID_MARCADOR_ASISTENCIA);
        }

        public Dictionary<string, object> prd_Insert_Marcador_Asistencia(T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia)
        {
            return new T_MAE_MARCADOR_ASISTENCIA_DA().prd_Insert_Marcador_Asistencia(o_Mae_Marcador_Asistencia);
        }

        public Dictionary<string, object> prd_Update_Marcador_Asistencia(T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia)
        {
            return new T_MAE_MARCADOR_ASISTENCIA_DA().prd_Update_Marcador_Asistencia(o_Mae_Marcador_Asistencia);
        }

        public List<T_MAE_MARCADOR_ASISTENCIA> prd_Select_Marcador_Asistencia()
        {
            return new T_MAE_MARCADOR_ASISTENCIA_DA().prd_Select_Marcador_Asistencia();
        }
    }
}
