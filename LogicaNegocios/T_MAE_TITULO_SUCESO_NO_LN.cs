using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TITULO_SUCESO_NO_LN
    {
        public List<T_MAE_TITULO_SUCESO_NO> prd_listar_tipo_suceso(int Id_Tipo_Suceso, int Id_Titulo_Origen)
        {
            return new T_MAE_TITULO_SUCESO_NO_DA().prd_listar_tipo_suceso(Id_Tipo_Suceso, Id_Titulo_Origen);
        }
        public Dictionary<string, object> prd_agregar_suceso_aga(T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO_SUCESO_NO)
        {
            return new T_MAE_TITULO_SUCESO_NO_DA().prd_agregar_suceso_aga(o_TMAE_TITULO_SUCESO_NO);
        }
        public Dictionary<string, object> prd_editar_suceso_aga(T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO_SUCESO_NO)
        {
            return new T_MAE_TITULO_SUCESO_NO_DA().prd_editar_suceso_aga(o_TMAE_TITULO_SUCESO_NO);
        }
        public T_MAE_TITULO_SUCESO_NO prd_get_titulo_suceso(T_MAE_TITULO_SUCESO_NO o_TMAE_TITULO_SUCESO_NO)
        {
            return new T_MAE_TITULO_SUCESO_NO_DA().prd_get_titulo_suceso(o_TMAE_TITULO_SUCESO_NO);
        }
        public List<T_MAE_TITULO_SUCESO_NO> prd_get_grupo_aga()
        {
            return new T_MAE_TITULO_SUCESO_NO_DA().prd_get_grupo_aga();
        }
    }
}
