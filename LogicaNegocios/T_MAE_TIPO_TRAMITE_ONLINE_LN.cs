using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_TRAMITE_ONLINE_LN
    {
        public List<T_MAE_TIPO_TRAMITE_ONLINE> Prd_SelPag_TipoTramite()
        {
            return new T_MAE_TIPO_TRAMITE_ONLINE_DA().Prd_SelPag_TipoTramite();
        }
    }
}
