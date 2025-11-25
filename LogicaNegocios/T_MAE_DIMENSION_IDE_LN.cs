using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_DIMENSION_IDE_LN
    {
        public List<T_MAE_DIMENSION_IDE> prd_pag_lista_dimension(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_DIMENSION_IDE_DA().prd_pag_lista_dimension(DESCRIPCION, page, pageSize);
        }
        public T_MAE_DIMENSION_IDE prd_detalle_dimension(T_MAE_DIMENSION_IDE o_Dimension)
        {
            return new T_MAE_DIMENSION_IDE_DA().prd_detalle_dimension(o_Dimension);
        }
        public Dictionary<string, object> prd_inserta_dimension(T_MAE_DIMENSION_IDE o_Dimension)
        {
            return new T_MAE_DIMENSION_IDE_DA().prd_inserta_dimension(o_Dimension);
        }
        public Dictionary<string, object> prd_actualiza_dimension(T_MAE_DIMENSION_IDE o_Dimension)
        {
            return new T_MAE_DIMENSION_IDE_DA().prd_actualiza_dimension(o_Dimension);
        }
        public List<T_MAE_DIMENSION_IDE> prd_lista_dimension_ide()
        {
            return new T_MAE_DIMENSION_IDE_DA().prd_lista_dimension_ide();
        }
    }
}
