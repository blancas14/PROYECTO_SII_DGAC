using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_NIVEL_EDUCATIVO_LN
    {
        public List<T_MAE_NIVEL_EDUCATIVO> PRD_SEL_PAG_NIVEL_EDUCATIVO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_NIVEL_EDUCATIVO_DA().PRD_SEL_PAG_NIVEL_EDUCATIVO(descripcion, NumPag, CantRegxPag);
        }
    }
}
