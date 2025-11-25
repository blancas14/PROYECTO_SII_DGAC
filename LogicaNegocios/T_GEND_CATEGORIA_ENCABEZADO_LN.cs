using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_CATEGORIA_ENCABEZADO_LN
    {
        public List<T_GEND_CATEGORIA_ENCABEZADO> prd_Search_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO p_Gend_Categoria_Encabezado, int NumPag, int CantRegxPag)
        {
            return new T_GEND_CATEGORIA_ENCABEZADO_DA().prd_Search_Categoria_Encabezado(p_Gend_Categoria_Encabezado, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> prd_Insert_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado)
        {
            return new T_GEND_CATEGORIA_ENCABEZADO_DA().prd_Insert_Categoria_Encabezado(o_Gend_Categoria_Encabezado);
        }

        public T_GEND_CATEGORIA_ENCABEZADO prd_Get_Categoria_Encabezado(string XID_CATEGORIA_ENCABEZADO)
        {
            return new T_GEND_CATEGORIA_ENCABEZADO_DA().prd_Get_Categoria_Encabezado(XID_CATEGORIA_ENCABEZADO);
        }

        public Dictionary<string, object> prd_Update_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado)
        {
            return new T_GEND_CATEGORIA_ENCABEZADO_DA().prd_Update_Categoria_Encabezado(o_Gend_Categoria_Encabezado);
        }

        public Dictionary<string, object> prd_Delete_Categoria_Encabezado(T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado)
        {
            return new T_GEND_CATEGORIA_ENCABEZADO_DA().prd_Delete_Categoria_Encabezado(o_Gend_Categoria_Encabezado);
        }

        public List<T_MAE_CATEGORIA_PVE> prd_Select_Categoria_Encabezado_Disponible()
        {
            return new T_GEND_CATEGORIA_ENCABEZADO_DA().prd_Select_Categoria_Encabezado_Disponible();
        }
    }
}
