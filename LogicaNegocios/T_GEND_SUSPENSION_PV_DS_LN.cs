using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_SUSPENSION_PV_DS_LN
    {
        public Dictionary<string, object> prd_inserta_det_suspension_pv(T_GEND_SUSPENSION_PV_DS o_TGEND_SUSPENSION_PV_DS)
        {
            return new T_GEND_SUSPENSION_PV_DS_DA().prd_inserta_det_suspension_pv(o_TGEND_SUSPENSION_PV_DS);
        }
    }
}
