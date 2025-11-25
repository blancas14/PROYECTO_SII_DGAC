using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_DOCUMENTO_DS_LN
    {
        public List<T_MAE_TIPO_DOCUMENTO_DS> prd_sel_tip_doc_ds()
        {
            return new T_MAE_TIPO_DOCUMENTO_DS_DA().prd_sel_tip_doc_ds();
        }
    }
}
