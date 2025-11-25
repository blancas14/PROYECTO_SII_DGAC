using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ARCHIVO_JIAC_LN
    {
        public List<T_MAE_TIPO_ARCHIVO_JIAC> prd_select_tipo_AchivoJIAC(string DESCRIPCION, int page, int PageSize)
        {
            return new T_MAE_TIPO_ARCHIVO_JIAC_DA().prd_select_tipo_AchivoJIAC(DESCRIPCION, page, PageSize);
        }
        public T_MAE_TIPO_ARCHIVO_JIAC prd_det_TArchivoJIAC(T_MAE_TIPO_ARCHIVO_JIAC o_MAE_TIPO_ARCHIVO_JIAC)
        {
            return new T_MAE_TIPO_ARCHIVO_JIAC_DA().prd_det_TArchivoJIAC(o_MAE_TIPO_ARCHIVO_JIAC);
        }
        public Dictionary<string, object> prd_inserta_TArchivoJIAC(T_MAE_TIPO_ARCHIVO_JIAC o_TMAE_TIPO_ARCHIVO_JIAC)
        {
            return new T_MAE_TIPO_ARCHIVO_JIAC_DA().prd_inserta_TArchivoJIAC(o_TMAE_TIPO_ARCHIVO_JIAC);
        }
        public Dictionary<string, object> prd_actualiza_TArchivoJIAC(T_MAE_TIPO_ARCHIVO_JIAC o_TMAE_TIPO_ARCHIVO_JIAC)
        {
            return new T_MAE_TIPO_ARCHIVO_JIAC_DA().prd_actualiza_TArchivoJIAC(o_TMAE_TIPO_ARCHIVO_JIAC);
        }
    }
}
