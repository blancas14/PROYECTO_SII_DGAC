using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_COMISION_OSOA_LN
    {
        public T_GENM_COMISION_OSOA prd_get_datos_oi(T_GENM_COMISION_OSOA o_ListaVerificacion)
        {
            return new T_GENM_COMISION_OSOA_DA().prd_get_datos_oi(o_ListaVerificacion);
        }
    }
}
