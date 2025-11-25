using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_POS_HC_ROTOR_COLA_PA_LN
    {
        public List<T_GEND_POS_HC_ROTOR_COLA_PA> prd_select_hc_rotor_cola()
        {
            return new T_GEND_POS_HC_ROTOR_COLA_PA_DA().prd_select_hc_rotor_cola();
        }
    }
}
