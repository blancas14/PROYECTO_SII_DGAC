using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SITUACION_AERONAVE_PA_LN
    {
        public List<T_MAE_SITUACION_AERONAVE_PA> prd_sel_situac_aeronave_pa()
        {
            return new T_MAE_SITUACION_AERONAVE_PA_DA().prd_sel_situac_aeronave_pa();
        }
    }
}
