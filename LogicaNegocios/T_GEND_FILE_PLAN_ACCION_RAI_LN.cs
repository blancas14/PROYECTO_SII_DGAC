using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_FILE_PLAN_ACCION_RAI_LN
    {
        public Dictionary<string, object> prd_insertar_file_plan_rai(T_GEND_FILE_PLAN_ACCION_RAI o_File)
        {
            return new T_GEND_FILE_PLAN_ACCION_RAI_DA().prd_insertar_file_plan_rai(o_File);
        }
        public T_GEND_FILE_PLAN_ACCION_RAI prd_get_pdf_plan_accion_rai(int Index)
        {
            return new T_GEND_FILE_PLAN_ACCION_RAI_DA().prd_get_pdf_plan_accion_rai(Index);
        }
        public T_GEND_FILE_PLAN_ACCION_RAI prd_pdf_plan_accion_rai(int Index)
        {
            return new T_GEND_FILE_PLAN_ACCION_RAI_DA().prd_pdf_plan_accion_rai(Index);
        }
    }
}
