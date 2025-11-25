using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_HABILITACION_EPT_LN
    {
        public List<T_MAE_HABILITACION_EPT> prd_select_habilitacion_ept(string XID_RAP_CERTI_OFI)
        {
            return new T_MAE_HABILITACION_EPT_DA().prd_select_habilitacion_ept(XID_RAP_CERTI_OFI);
        }
    }
}
