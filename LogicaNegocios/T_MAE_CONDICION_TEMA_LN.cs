using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CONDICION_TEMA_LN
    {
        public List<T_MAE_CONDICION_TEMA> PRD_SEL_PAG_CONDICION_TEMA(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_CONDICION_TEMA_DA().PRD_SEL_PAG_CONDICION_TEMA(descripcion, NumPag, CantRegxPag);
        }
    }
}
