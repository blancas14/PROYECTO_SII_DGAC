using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_MOT_AERO_IDEN_DIS_LI_PA_LN
    {
        public Dictionary<string, object> prd_inserta_mot_aero_iden_pa(T_GEND_MOT_AERO_IDEN_DIS_LI_PA o_TGEND_AERONAVEPABANDEJA)
        {
            return new T_GEND_MOT_AERO_IDEN_DIS_LI_PA_DA().prd_inserta_mot_aero_iden_pa(o_TGEND_AERONAVEPABANDEJA);
        }
    }
}
