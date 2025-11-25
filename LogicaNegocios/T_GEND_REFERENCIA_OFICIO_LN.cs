using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_REFERENCIA_OFICIO_LN
    {
        public Dictionary<string, object> prd_inserta_referencia_oficio(T_GEND_REFERENCIA_OFICIO o_TGEND_REFERENCIA_OFICIO)
        {
            return new T_GEND_REFERENCIA_OFICIO_DA().prd_inserta_referencia_oficio(o_TGEND_REFERENCIA_OFICIO);
        }
        public Dictionary<string, object> prd_actual_referencia_oficio(T_GEND_REFERENCIA_OFICIO o_TGEND_REFERENCIA_OFICIO)
        {
            return new T_GEND_REFERENCIA_OFICIO_DA().prd_actual_referencia_oficio(o_TGEND_REFERENCIA_OFICIO);
        }
    }
}
