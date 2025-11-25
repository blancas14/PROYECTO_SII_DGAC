using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_NATURALEZA_VUELO_LN
    {
        public List<T_MAE_NATURALEZA_VUELO> prd_pag_lista_natu_vuelo(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_NATURALEZA_VUELO_DA().prd_pag_lista_natu_vuelo(DESCRIPCION, page, pageSize);
        }
        public T_MAE_NATURALEZA_VUELO prd_detalle_natu_vuelo(T_MAE_NATURALEZA_VUELO o_Naturaleza)
        {
            return new T_MAE_NATURALEZA_VUELO_DA().prd_detalle_natu_vuelo(o_Naturaleza);
        }
        public Dictionary<string, object> prd_inserta_natu_vuelo(T_MAE_NATURALEZA_VUELO o_Naturaleza)
        {
            return new T_MAE_NATURALEZA_VUELO_DA().prd_inserta_natu_vuelo(o_Naturaleza);
        }
        public Dictionary<string, object> prd_actualiza_natu_vuelo(T_MAE_NATURALEZA_VUELO o_Naturaleza)
        {
            return new T_MAE_NATURALEZA_VUELO_DA().prd_actualiza_natu_vuelo(o_Naturaleza);
        }
    }
}
