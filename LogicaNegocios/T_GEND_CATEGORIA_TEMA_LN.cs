using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_CATEGORIA_TEMA_LN
    {
        public List<T_GEND_CATEGORIA_TEMA> prd_Search_Categoria_Tema(T_GEND_CATEGORIA_TEMA p_Gend_Categoria_Tema, int NumPag, int CantRegxPag)
        {
            return new T_GEND_CATEGORIA_TEMA_DA().prd_Search_Categoria_Tema(p_Gend_Categoria_Tema, NumPag, CantRegxPag);
        }

        public T_GEND_CATEGORIA_TEMA prd_Get_Categoria_Tema(string XID_CATEGORIA_TEMA)
        {
            return new T_GEND_CATEGORIA_TEMA_DA().prd_Get_Categoria_Tema(XID_CATEGORIA_TEMA);
        }

        public Dictionary<string, object> prd_Insert_Categoria_Tema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            return new T_GEND_CATEGORIA_TEMA_DA().prd_Insert_Categoria_Tema(o_Gend_Categoria_Tema);
        }

        public Dictionary<string, object> prd_Update_Categoria_Tema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            return new T_GEND_CATEGORIA_TEMA_DA().prd_Update_Categoria_Tema(o_Gend_Categoria_Tema);
        }

        public Dictionary<string, object> prd_Delete_Categoria_Tema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            return new T_GEND_CATEGORIA_TEMA_DA().prd_Delete_Categoria_Tema(o_Gend_Categoria_Tema);
        }

        public List<T_MAE_TEMA_PVE> prd_Select_Categoria_Tema_Disponible(string XID_CATEGORIA_PVE)
        {
            return new T_GEND_CATEGORIA_TEMA_DA().prd_Select_Categoria_Tema_Disponible(XID_CATEGORIA_PVE);
        }
    }
}
