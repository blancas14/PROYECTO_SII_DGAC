using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ASIG_INSPECTOR_PA_LN
    {
        public Dictionary<string, object> prd_inserta_asig_inspector(T_GEND_ASIG_INSPECTOR_PA o_TGENM_ASIGINSPECTOR)
        {
            return new T_GEND_ASIG_INSPECTOR_PA_DA().prd_inserta_asig_inspector(o_TGENM_ASIGINSPECTOR);
        }
        public List<T_GEND_ASIG_INSPECTOR_PA> prd_select_inspect_asignados(string XASIGNACION)
        {
            return new T_GEND_ASIG_INSPECTOR_PA_DA().prd_select_inspect_asignados(XASIGNACION);
        }

    }
}
