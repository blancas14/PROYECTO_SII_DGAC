using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESTADO_CERTI_OFI_LN
    {
        public List<T_MAE_ESTADO_CERTI_OFI> prd_Select_Estado_Certi_Ofi()
        {
            return new T_MAE_ESTADO_CERTI_OFI_DA().prd_Select_Estado_Certi_Ofi();
        }
    }
}
