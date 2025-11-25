using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos;
using Entidades;

namespace LogicaNegocios
{
    public class T_MAE_TIEMPO_SANCION_LN
    {
        public List<T_MAE_TIEMPO_SANCION> prd_sel_pag_tiempo_sancion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIEMPO_SANCION_DA().prd_sel_pag_tiempo_sancion(descripcion, NumPag, CantRegxPag);
        }
    }
}
