using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_INSPECTOR_PA_LN
    {
        public List<T_GENM_INSPECTOR_PA> prd_lista_Inspectores()
        {
            return new T_GENM_INSPECTOR_PA_DA().prd_lista_Inspectores();
        }
        public List<T_GENM_INSPECTOR_PA> prd_lista_Inspectores2()
        {
            return new T_GENM_INSPECTOR_PA_DA().prd_lista_Inspectores2();
        }
    }
}
