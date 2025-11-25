using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_MAE_TIPO_RESULTADO_LN
    {
        public List<T_MAE_TIPO_RESULTADO> prd_sel_pag_tipo_resultado(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_RESULTADO_DA().prd_sel_pag_tipo_resultado(descripcion, NumPag, CantRegxPag);
        }
    }
}
