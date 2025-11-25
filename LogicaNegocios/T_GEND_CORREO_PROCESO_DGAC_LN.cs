using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_CORREO_PROCESO_DGAC_LN
    {
        public List<T_GEND_CORREO_PROCESO_DGAC> prd_select_correo_cc(string Index)
        {
            return new T_GEND_CORREO_PROCESO_DGAC_DA().prd_select_correo_cc(Index);
        }
        public T_GEND_CORREO_PROCESO_DGAC prd_det_correo_proceso(string Index)
        {
            return new T_GEND_CORREO_PROCESO_DGAC_DA().prd_det_correo_proceso(Index);
        }
    }
}
