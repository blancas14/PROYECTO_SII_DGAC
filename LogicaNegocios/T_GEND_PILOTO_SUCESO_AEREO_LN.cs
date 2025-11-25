using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_PILOTO_SUCESO_AEREO_LN
    {
        public List<T_MAE_TIPO_LICENCIA> prd_select_tipo_licencia()
        {
            return new T_GEND_PILOTO_SUCESO_AEREO_DA().prd_select_tipo_licencia();
        }

        public List<T_GEND_PILOTO_SUCESO_AEREO> prd_autocomplete_nro_licencia(string NRO_LICENCIA)
        {
            return new T_GEND_PILOTO_SUCESO_AEREO_DA().prd_autocomplete_nro_licencia(NRO_LICENCIA);
        }

        public T_GEND_PILOTO_SUCESO_AEREO prd_get_piloto_suceso(string XID_LICENCIA)
        {
            return new T_GEND_PILOTO_SUCESO_AEREO_DA().prd_get_piloto_suceso(XID_LICENCIA);
        }

        public List<T_MAE_NACIONALIDAD> prd_select_nacionalidad()
        {
            return new T_GEND_PILOTO_SUCESO_AEREO_DA().prd_select_nacionalidad();
        }
    }
}
