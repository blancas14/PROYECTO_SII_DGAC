using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_MODELO_RPAS_LN
    {
        public List<T_MAE_MODELO_RPAS> prd_Search_Modelo_Rpas(T_MAE_MODELO_RPAS p_Mae_Modelo_Rpas, int NumPag, int CantRegxPag)
        {
            return new T_MAE_MODELO_RPAS_DA().prd_Search_Modelo_Rpas(p_Mae_Modelo_Rpas, NumPag, CantRegxPag);
        }

        public T_MAE_MODELO_RPAS prd_Get_Modelo_Rpas(string XID_CATEGORIA_PVE)
        {
            return new T_MAE_MODELO_RPAS_DA().prd_Get_Modelo_Rpas(XID_CATEGORIA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Modelo_Rpas(T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas)
        {
            return new T_MAE_MODELO_RPAS_DA().prd_Insert_Modelo_Rpas(o_Mae_Modelo_Rpas);
        }

        public Dictionary<string, object> prd_Update_Modelo_Rpas(T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas)
        {
            return new T_MAE_MODELO_RPAS_DA().prd_Update_Modelo_Rpas(o_Mae_Modelo_Rpas);
        }
    }
}
