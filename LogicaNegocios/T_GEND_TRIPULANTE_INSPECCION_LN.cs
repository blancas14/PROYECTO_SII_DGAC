using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_TRIPULANTE_INSPECCION_LN
    {
        public List<T_GEND_TRIPULANTE_INSPECCION> prd_lista_inspeccion_personal(string Index)
        {
            return new T_GEND_TRIPULANTE_INSPECCION_DA().prd_lista_inspeccion_personal(Index);
        }
    }
}
