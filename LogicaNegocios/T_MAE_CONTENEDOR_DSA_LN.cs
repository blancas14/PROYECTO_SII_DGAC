using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CONTENEDOR_DSA_LN
    {
        public List<T_MAE_CONTENEDOR_DSA> prd_lista_contenedor()
        {
            return new T_MAE_CONTENEDOR_DSA_DA().prd_lista_contenedor();
        }
        public List<T_MAE_CONTENEDOR_DSA> prd_pag_lista_contenedor(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_CONTENEDOR_DSA_DA().prd_pag_lista_contenedor(DESCRIPCION, page, pageSize);
        }
        public T_MAE_CONTENEDOR_DSA prd_detalle_contenedor(T_MAE_CONTENEDOR_DSA o_Contenedor)
        {
            return new T_MAE_CONTENEDOR_DSA_DA().prd_detalle_contenedor(o_Contenedor);
        }
        public Dictionary<string, object> prd_inserta_contenedor(T_MAE_CONTENEDOR_DSA o_Contenedor)
        {
            return new T_MAE_CONTENEDOR_DSA_DA().prd_inserta_contenedor(o_Contenedor);
        }
        public Dictionary<string, object> prd_actualiza_contenedor(T_MAE_CONTENEDOR_DSA o_Contenedor)
        {
            return new T_MAE_CONTENEDOR_DSA_DA().prd_actualiza_contenedor(o_Contenedor);
        }
    }
}
