using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PASO_PERMISO_AUT_LN
    {
        public List<T_GEND_PASO_PERMISO_AUT> PRD_SEL_OBS_PASO_COMPROMETEDOR(T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT)
        {
            return new T_GENM_PASO_PERMISO_AUT_DA().PRD_SEL_OBS_PASO_COMPROMETEDOR(o_GENM_PASO_PERMISO_AUT);
        }
    }
}
