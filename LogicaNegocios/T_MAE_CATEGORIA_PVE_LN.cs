using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CATEGORIA_PVE_LN
    {
        public List<T_MAE_CATEGORIA_PVE> prd_Search_Categoria_Pve(T_MAE_CATEGORIA_PVE p_Mae_Categoria_Pve, int NumPag, int CantRegxPag)
        {
            return new T_MAE_CATEGORIA_PVE_DA().prd_Search_Categoria_Pve(p_Mae_Categoria_Pve, NumPag, CantRegxPag);
        }

        public T_MAE_CATEGORIA_PVE prd_Get_Categoria_Pve(string XID_CATEGORIA_PVE)
        {
            return new T_MAE_CATEGORIA_PVE_DA().prd_Get_Categoria_Pve(XID_CATEGORIA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Categoria_Pve(T_MAE_CATEGORIA_PVE o_Mae_Categoria_Pve)
        {
            return new T_MAE_CATEGORIA_PVE_DA().prd_Insert_Categoria_Pve(o_Mae_Categoria_Pve);
        }

        public Dictionary<string, object> prd_Update_Categoria_Pve(T_MAE_CATEGORIA_PVE o_Mae_Categoria_Pve)
        {
            return new T_MAE_CATEGORIA_PVE_DA().prd_Update_Categoria_Pve(o_Mae_Categoria_Pve);
        }

        public List<T_MAE_CATEGORIA_PVE> prd_Select_Categoria_Pve()
        {
            return new T_MAE_CATEGORIA_PVE_DA().prd_Select_Categoria_Pve();
        }
    }
}
