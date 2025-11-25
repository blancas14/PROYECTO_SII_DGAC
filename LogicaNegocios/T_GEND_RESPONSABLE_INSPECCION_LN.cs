using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_RESPONSABLE_INSPECCION_LN
    {
        public List<T_GEND_RESPONSABLE_INSPECCION> prd_lista_inspeccion_responsa(string Index)
        {
            return new T_GEND_RESPONSABLE_INSPECCION_DA().prd_lista_inspeccion_responsa(Index);
        }
    }
}
