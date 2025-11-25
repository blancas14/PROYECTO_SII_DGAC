using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_MODELO_AERON_PA_LIC_LN
    {
        public List<T_MAE_MODELO_AERON_PA_LIC> prd_sel_modelo_aeroanve_lic()
        {
            return new T_MAE_MODELO_AERON_PA_LIC_DA().prd_sel_modelo_aeroanve_lic();
        }
    }
}
