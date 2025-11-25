using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_MARCA_RPAS_LN
    {
        public List<T_MAE_MARCA_RPAS> prd_Search_Marca_Rpas(T_MAE_MARCA_RPAS p_Mae_Marca_Rpas, int NumPag, int CantRegxPag)
        {
            return new T_MAE_MARCA_RPAS_DA().prd_Search_Marca_Rpas(p_Mae_Marca_Rpas, NumPag, CantRegxPag);
        }

        public T_MAE_MARCA_RPAS prd_Get_Marca_Rpas(string XID_CATEGORIA_PVE)
        {
            return new T_MAE_MARCA_RPAS_DA().prd_Get_Marca_Rpas(XID_CATEGORIA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Marca_Rpas(T_MAE_MARCA_RPAS o_Mae_Marca_Rpas)
        {
            return new T_MAE_MARCA_RPAS_DA().prd_Insert_Marca_Rpas(o_Mae_Marca_Rpas);
        }

        public Dictionary<string, object> prd_Update_Marca_Rpas(T_MAE_MARCA_RPAS o_Mae_Marca_Rpas)
        {
            return new T_MAE_MARCA_RPAS_DA().prd_Update_Marca_Rpas(o_Mae_Marca_Rpas);
        }

        public List<T_MAE_MARCA_RPAS> prd_Select_Marca_Rpas()
        {
            return new T_MAE_MARCA_RPAS_DA().prd_Select_Marca_Rpas();
        }
    }
}
