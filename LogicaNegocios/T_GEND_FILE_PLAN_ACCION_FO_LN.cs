using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_FILE_PLAN_ACCION_FO_LN
    {
        public Dictionary<string, object> prd_insertar_file_plan(T_GEND_FILE_PLAN_ACCION_FO o_File)
        {
            return new T_GEND_FILE_PLAN_ACCION_FO_DA().prd_insertar_file_plan(o_File);
        }
    }
}
