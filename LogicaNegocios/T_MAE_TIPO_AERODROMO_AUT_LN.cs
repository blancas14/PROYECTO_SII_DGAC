using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_AERODROMO_AUT_LN
    {
        public List<T_MAE_TIPO_AERODROMO_AUT> PRD_PAG_TIPO_AERODROMO_AUT(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_AERODROMO_AUT_DA().PRD_PAG_TIPO_AERODROMO_AUT(descripcion, NumPag, CantRegxPag);
        }
    }
}
