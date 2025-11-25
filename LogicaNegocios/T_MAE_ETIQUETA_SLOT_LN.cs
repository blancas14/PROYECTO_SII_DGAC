using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ETIQUETA_SLOT_LN
    {
        public List<T_MAE_ETIQUETA_SLOT> prd_select_etiqueta_slot()
        {
            return new T_MAE_ETIQUETA_SLOT_DA().prd_select_etiqueta_slot();
        }
    }
}
