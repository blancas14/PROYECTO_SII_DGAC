using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_AERONAVE_RAI_LN
    {
        public List<T_GENM_AERONAVE_RAI> prd_lista_datos_aero_lic(string Index)
        {
            return new T_GENM_AERONAVE_RAI_DA().prd_lista_datos_aero_lic(Index);
        }
        public List<T_GENM_AERONAVE_RAI> prd_lista_rai_aero_lic(string Index)
        {
            return new T_GENM_AERONAVE_RAI_DA().prd_lista_rai_aero_lic(Index);
        }
    }
}
