using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_CATEGORIA_TEMA_RPAS_LN
    {
        public List<T_GEND_CATEGORIA_TEMA_RPAS> prd_Search_Categoria_Tema_RPAS(T_GEND_CATEGORIA_TEMA_RPAS p_Gend_Categoria_Tema_RPAS, int NumPag, int CantRegxPag)
        {
            return new T_GEND_CATEGORIA_TEMA_RPAS_DA().prd_Search_Categoria_Tema_RPAS(p_Gend_Categoria_Tema_RPAS, NumPag, CantRegxPag);
        }

        public T_GEND_CATEGORIA_TEMA_RPAS prd_Get_Categoria_Tema_RPAS(string XID_CATEGORIA_TEMA_RPAS)
        {
            return new T_GEND_CATEGORIA_TEMA_RPAS_DA().prd_Get_Categoria_Tema_RPAS(XID_CATEGORIA_TEMA_RPAS);
        }

        public Dictionary<string, object> prd_Insert_Categoria_Tema_RPAS(T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS)
        {
            return new T_GEND_CATEGORIA_TEMA_RPAS_DA().prd_Insert_Categoria_Tema_RPAS(o_Gend_Categoria_Tema_RPAS);
        }

        public Dictionary<string, object> prd_Update_Categoria_Tema_RPAS(T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS)
        {
            return new T_GEND_CATEGORIA_TEMA_RPAS_DA().prd_Update_Categoria_Tema_RPAS(o_Gend_Categoria_Tema_RPAS);
        }

        public List<T_MAE_TEMA_RPAS_PVE> prd_Select_Categoria_Tema_RPAS_Disponible(string XID_CATEGORIA_RPAS_PVE)
        {
            return new T_GEND_CATEGORIA_TEMA_RPAS_DA().prd_Select_Categoria_Tema_RPAS_Disponible(XID_CATEGORIA_RPAS_PVE);
        }
    }
}
