using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_COPIA_OFICIO_LN
    {
        public Dictionary<string, object> prd_inserta_copia_oficio(T_GEND_COPIA_OFICIO o_TGEND_COPIA_OFICIO)
        {
            return new T_GEND_COPIA_OFICIO_DA().prd_inserta_copia_oficio(o_TGEND_COPIA_OFICIO);
        }
        public Dictionary<string, object> prd_actualiza_copia_oficio(T_GEND_COPIA_OFICIO o_TGEND_COPIA_OFICIO)
        {
            return new T_GEND_COPIA_OFICIO_DA().prd_actualiza_copia_oficio(o_TGEND_COPIA_OFICIO);
        }
        public Dictionary<string, object> prd_actual_estado_cop_ofi(T_GEND_COPIA_OFICIO o_TGEND_COPIA_OFICIO)
        {
            return new T_GEND_COPIA_OFICIO_DA().prd_actual_estado_cop_ofi(o_TGEND_COPIA_OFICIO);
        }
    }
}
