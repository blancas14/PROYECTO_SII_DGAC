using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_DOCU_DISCREPANCIA_LN
    {
        public List<T_MAE_TIPO_DOCU_DISCREPANCIA> prd_sel_tip_doc_discrepancia()
        {
            return new T_MAE_TIPO_DOCU_DISCREPANCIA_DA().prd_sel_tip_doc_discrepancia();
        }
    }
}
