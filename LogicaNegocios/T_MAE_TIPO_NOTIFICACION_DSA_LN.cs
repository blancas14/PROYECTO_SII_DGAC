using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_NOTIFICACION_DSA_LN
    {
        public T_MAE_TIPO_NOTIFICACION_DSA prd_sel_tipo_notificacion(int In_Tipo_Notificacion)
        {
            return new T_MAE_TIPO_NOTIFICACION_DSA_DA().prd_sel_tipo_notificacion(In_Tipo_Notificacion);
        }
        public List<T_MAE_TIPO_NOTIFICACION_DSA> prd_pag_lista_tipo_noti(int Id_Coordinacion_Tecnica, string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_MAE_TIPO_NOTIFICACION_DSA_DA().prd_pag_lista_tipo_noti(Id_Coordinacion_Tecnica, DESCRIPCION, page, pageSize);
        }
        public T_MAE_TIPO_NOTIFICACION_DSA prd_det_tipo_notificacion(T_MAE_TIPO_NOTIFICACION_DSA o_Tipo_Notificacion)
        {
            return new T_MAE_TIPO_NOTIFICACION_DSA_DA().prd_det_tipo_notificacion(o_Tipo_Notificacion);
        }
        public Dictionary<string, object> prd_inserta_tipo_notificacion(T_MAE_TIPO_NOTIFICACION_DSA o_Tipo_Notificacion)
        {
            return new T_MAE_TIPO_NOTIFICACION_DSA_DA().prd_inserta_tipo_notificacion(o_Tipo_Notificacion);
        }
        public Dictionary<string, object> prd_update_tipo_notificacion(T_MAE_TIPO_NOTIFICACION_DSA o_Tipo_Notificacion)
        {
            return new T_MAE_TIPO_NOTIFICACION_DSA_DA().prd_update_tipo_notificacion(o_Tipo_Notificacion);
        }
    }
}
