using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ARCHIVO_EXTRANET_LN
    {
        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> prd_sel_tip_archivo_ext()
        {
            return new T_MAE_TIPO_ARCHIVO_EXTRANET_DA().prd_sel_tip_archivo_ext();
        }
        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> prd_sel_pag_tipo_archivo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_ARCHIVO_EXTRANET_DA().prd_sel_pag_tipo_archivo(descripcion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_tip_archivo_ext(T_MAE_TIPO_ARCHIVO_EXTRANET o_T_MAE_TIPO_ARCHIVO_EXTRANET)
        {
            return new T_MAE_TIPO_ARCHIVO_EXTRANET_DA().prd_inserta_tip_archivo_ext(o_T_MAE_TIPO_ARCHIVO_EXTRANET);
        }
        public Dictionary<string, object> prd_update_tip_archivo_ext(T_MAE_TIPO_ARCHIVO_EXTRANET o_T_MAE_TIPO_ARCHIVO_EXTRANET)
        {
            return new T_MAE_TIPO_ARCHIVO_EXTRANET_DA().prd_update_tip_archivo_ext(o_T_MAE_TIPO_ARCHIVO_EXTRANET);
        }
        public T_MAE_TIPO_ARCHIVO_EXTRANET prd_get_tip_archivo_ext(T_MAE_TIPO_ARCHIVO_EXTRANET o_T_MAE_TIPO_ARCHIVO_EXTRANET)
        {
            return new T_MAE_TIPO_ARCHIVO_EXTRANET_DA().prd_get_tip_archivo_ext(o_T_MAE_TIPO_ARCHIVO_EXTRANET);
        }

    }
}
