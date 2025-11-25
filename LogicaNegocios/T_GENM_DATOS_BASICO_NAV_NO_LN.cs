using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DATOS_BASICO_NAV_NO_LN
    {
        public List<T_GENM_DATOS_BASICO_NAV_NO> prd_lista_datos_basico_nav(string Index)
        {
            return new T_GENM_DATOS_BASICO_NAV_NO_DA().prd_lista_datos_basico_nav(Index);
        }
    }
}
