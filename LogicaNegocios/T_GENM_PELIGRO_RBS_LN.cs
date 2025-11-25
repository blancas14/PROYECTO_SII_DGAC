using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PELIGRO_RBS_LN
    {
        public List<T_GENM_PELIGRO_RBS> prd_get_peligro_rbs()
        {
            return new T_GENM_PELIGRO_RBS_DA().prd_get_peligro_rbs();
        }
    }
}
