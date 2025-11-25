using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_INFRACTOR_LN
    {
        public List<T_MAE_INFRACTOR> prd_select_infractor(string Id_Tipo_Infractor, string flg_aprobado)
        {
            return new T_MAE_INFRACTOR_DA().prd_select_infractor(Id_Tipo_Infractor, flg_aprobado);
        }
    }
}
