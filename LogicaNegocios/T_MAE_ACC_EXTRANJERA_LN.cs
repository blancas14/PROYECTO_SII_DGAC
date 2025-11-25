using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_MAE_ACC_EXTRANJERA_LN
    {
        public List<T_MAE_ACC_EXTRANJERA> prd_select_acc_extranjera()
        {
            return new T_MAE_ACC_EXTRANJERA_DA().prd_select_acc_extranjera();
        }
    }
}
