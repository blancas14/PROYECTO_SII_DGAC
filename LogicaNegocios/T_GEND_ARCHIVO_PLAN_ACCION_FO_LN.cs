using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_PLAN_ACCION_FO_LN
    {
        public T_GEND_ARCHIVO_PLAN_ACCION_FO prd_get_archivo_user(string Index)
        {
            return new T_GEND_ARCHIVO_PLAN_ACCION_FO_DA().prd_get_archivo_user(Index);
        }
        public T_GEND_ARCHIVO_PLAN_ACCION_FO prd_get_pdf_plan_accion(int Index)
        {
            return new T_GEND_ARCHIVO_PLAN_ACCION_FO_DA().prd_get_pdf_plan_accion(Index);
        }
    }
}
