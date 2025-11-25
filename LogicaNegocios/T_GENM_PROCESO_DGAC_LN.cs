using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROCESO_DGAC_LN
    {
        public T_GENM_PROCESO_DGAC prd_proceso_correo(int In_Codigo)
        {
            return new T_GENM_PROCESO_DGAC_DA().prd_proceso_correo(In_Codigo);
        }
        public List<T_GEND_CORREO_PROCESO_DGAC> prd_get_inspector_ipm_ipo(T_GENM_SUCESO_NO o_Suceso)
        {
            return new T_GENM_PROCESO_DGAC_DA().prd_get_inspector_ipm_ipo(o_Suceso);
        }
    }
}
