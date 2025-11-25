using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_AUTORIZACION_LN
    {
        public List<T_MAE_TIPO_AUTORIZACION> prd_select_autorizacion_origen()
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_select_autorizacion_origen();
        }

        public List<T_MAE_TIPO_AUTORIZACION> prd_select_autorizacion(string Autorizacion_Origen)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_select_autorizacion(Autorizacion_Origen);
        }

        public List<T_MAE_TIPO_AUTORIZACION> prd_pagina_tipo_autorizacion(string DESCRIPCION)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_pagina_tipo_autorizacion(DESCRIPCION);
        }

        public T_MAE_TIPO_AUTORIZACION prd_get_tipo_autorizacion(int ID_TIPO_AUTORIZACION)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_get_tipo_autorizacion(ID_TIPO_AUTORIZACION);
        }

        public Dictionary<string, object> prd_create_tipo_autorizacion(T_MAE_TIPO_AUTORIZACION o_TipoAutorizacion)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_create_tipo_autorizacion(o_TipoAutorizacion);
        }

        public Dictionary<string, object> prd_update_tipo_autorizacion(T_MAE_TIPO_AUTORIZACION o_TipoAutorizacion)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_update_tipo_autorizacion(o_TipoAutorizacion);
        }
        public Dictionary<string, object> prd_inserta_gend_tip_auto_tip_act(T_GEND_TIP_AUTO_TIP_ACTIV o_TipoAutorizacion)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_inserta_gend_tip_auto_tip_act(o_TipoAutorizacion);
        }
        public string prd_select_gend_tip_auto_act(string Id_Autorizacion)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().prd_select_gend_tip_auto_act(Id_Autorizacion);
        }
        public List<T_MAE_TIPO_AUTORIZACION> Prd_Select_Tipo_Autorizacion(string objOption)
        {
            return new T_MAE_TIPO_AUTORIZACION_DA().Prd_Select_Tipo_Autorizacion(objOption);
        }
    }
}
