using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_DOCUMENTO_BAJA_LN
    {
        public List<T_MAE_TIPO_DOCUMENTO_BAJA> prd_sel_tipo_doc_baja()
        {
            return new T_MAE_TIPO_DOCUMENTO_BAJA_DA().prd_sel_tipo_doc_baja();
        }
    }
}
