using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_CAMBIO_MATRICULA_PA_LN
    {
        public List<T_MAE_TIPO_CAMBIO_MATRICULA_PA> prd_sel_tip_cambio_matricula()
        {
            return new T_MAE_TIPO_CAMBIO_MATRICULA_PA_DA().prd_sel_tip_cambio_matricula();
        }

    }
}
