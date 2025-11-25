using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios 
{
    public class T_MAE_MOTIVO_INSPECCION_LN
    {

        public List<T_MAE_MOTIVO_INSPECCION> prd_select_motivo_inspeccion()
        {
            return new T_MAE_MOTIVO_INSPECCION_DA().prd_select_motivo_inspeccion();
        }
    }
}
