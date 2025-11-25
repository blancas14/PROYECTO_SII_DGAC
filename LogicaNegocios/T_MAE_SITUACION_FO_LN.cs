using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SITUACION_FO_LN
    {
        public List<T_MAE_SITUACION_FO> prd_select_situacion_fo()
        {
            return new T_MAE_SITUACION_FO_DA().prd_select_situacion_fo();
        }
    }
}
