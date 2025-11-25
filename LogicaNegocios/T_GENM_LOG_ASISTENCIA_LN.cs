using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_LOG_ASISTENCIA_LN
    {
        public List<T_GENM_LOG_ASISTENCIA> prd_Search_Log_Asistencia(T_GENM_LOG_ASISTENCIA p_Genm_Log_Asistencia, int NumPag, int CantRegxPag)
        {
            return new T_GENM_LOG_ASISTENCIA_DA().prd_Search_Log_Asistencia(p_Genm_Log_Asistencia, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> prd_Insert_Log_Asistencia(T_GENM_LOG_ASISTENCIA o_Mae_Log_Asistencia)
        {
            return new T_GENM_LOG_ASISTENCIA_DA().prd_Insert_Log_Asistencia(o_Mae_Log_Asistencia);
        }

        public DateTime prd_Get_Ultimo_Timestamp(string XID_MARCADOR_ASISTENCIA)
        {
            return new T_GENM_LOG_ASISTENCIA_DA().prd_Get_Ultimo_Timestamp(XID_MARCADOR_ASISTENCIA);
        }
    }
}
