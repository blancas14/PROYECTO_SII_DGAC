using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_DET_CONTENEDOR_DSA_LN
    {
        public T_GEND_DET_CONTENEDOR_DSA prd_get_det_contenido_lista(T_GEND_DET_CONTENEDOR_DSA o_TGEND_DET_CONTENEDOR_DSA)
        {
            return new T_GEND_DET_CONTENEDOR_DSA_DA().prd_get_det_contenido_lista(o_TGEND_DET_CONTENEDOR_DSA);
        }

        public Dictionary<string, object> prd_inserta_det_contenido(T_GEND_DET_CONTENEDOR_DSA o_TGEND_DET_CONTENEDOR_DSA)
        {
            return new T_GEND_DET_CONTENEDOR_DSA_DA().prd_inserta_det_contenido(o_TGEND_DET_CONTENEDOR_DSA);
        }
    }
}
