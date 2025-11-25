using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SITUACION_SLOT_LN
    {
        public List<T_MAE_SITUACION_SLOT> prd_select_situacion_slot()
        {
            return new T_MAE_SITUACION_SLOT_DA().prd_select_situacion_slot();
        }
    }
}
