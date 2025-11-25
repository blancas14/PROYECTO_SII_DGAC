using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TRAMITE_EVALUACION_LN
    {
        public List<T_MAE_TRAMITE_EVALUACION> prd_sel_tramite_eval()
        {
            return new T_MAE_TRAMITE_EVALUACION_DA().prd_sel_tramite_eval();
        }
    }
}
