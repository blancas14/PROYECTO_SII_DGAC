using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_FACTOR_PS_LN
    {
        public List<T_MAE_FACTOR_PS> prd_pag_lista_factor(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_FACTOR_PS_DA().prd_pag_lista_factor(DESCRIPCION, page, pageSize);
        }
        public T_MAE_FACTOR_PS prd_detalle_factor(T_MAE_FACTOR_PS o_Factor)
        {
            return new T_MAE_FACTOR_PS_DA().prd_detalle_factor(o_Factor);
        }
        public Dictionary<string, object> prd_inserta_factor(T_MAE_FACTOR_PS o_Factor)
        {
            return new T_MAE_FACTOR_PS_DA().prd_inserta_factor(o_Factor);
        }
        public Dictionary<string, object> prd_actualiza_factor(T_MAE_FACTOR_PS o_Factor)
        {
            return new T_MAE_FACTOR_PS_DA().prd_actualiza_factor(o_Factor);
        }
        public List<T_MAE_FACTOR_PS> prd_select_factor()
        {
            return new T_MAE_FACTOR_PS_DA().prd_select_factor();
        }
    }
}
