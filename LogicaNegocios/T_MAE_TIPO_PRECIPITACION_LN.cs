using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_PRECIPITACION_LN
    {
        public List<T_MAE_TIPO_PRECIPITACION> prd_pag_tipo_precipitacion(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_TIPO_PRECIPITACION_DA().prd_pag_tipo_precipitacion(DESCRIPCION, page, pageSize);
        }
        public T_MAE_TIPO_PRECIPITACION prd_det_tipo_precipitacion(T_MAE_TIPO_PRECIPITACION o_Precipitacion)
        {
            return new T_MAE_TIPO_PRECIPITACION_DA().prd_det_tipo_precipitacion(o_Precipitacion);
        }
        public Dictionary<string, object> prd_inserta_tipo_precipita(T_MAE_TIPO_PRECIPITACION o_Precipitacion)
        {
            return new T_MAE_TIPO_PRECIPITACION_DA().prd_inserta_tipo_precipita(o_Precipitacion);
        }
        public Dictionary<string, object> prd_actualiza_tipo_precipita(T_MAE_TIPO_PRECIPITACION o_Precipitacion)
        {
            return new T_MAE_TIPO_PRECIPITACION_DA().prd_actualiza_tipo_precipita(o_Precipitacion);
        }
    }
}
