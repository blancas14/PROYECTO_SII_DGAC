using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SOLICITUD_AERONAVE_PA_LN
    {
        public List<T_GENM_SOLICITUD_AERONAVE_PA> prd_select_sol_aero_pa(int ID_TIPO_PARQUE_AEREO)
        {
            return new T_GENM_SOLICITUD_AERONAVE_PA_DA().prd_select_sol_aero_pa(ID_TIPO_PARQUE_AEREO);
        }
    }
}
