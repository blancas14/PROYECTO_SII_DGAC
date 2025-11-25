using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_COBERTURA_SEGURO_LN
    {
        public Dictionary<string, object> prd_inserta_cobertura(T_GEND_COBERTURA_SEGURO oCobertura)
        {
            return new T_GEND_COBERTURA_SEGURO_DA().prd_inserta_cobertura(oCobertura);
        }
        public List<T_GEND_COBERTURA_SEGURO> prd_detalle_cobertura_seguros(T_GENM_SEGUROS oCobertura)
        {
            return new T_GEND_COBERTURA_SEGURO_DA().prd_detalle_cobertura_seguros(oCobertura);
        }
    }
}
