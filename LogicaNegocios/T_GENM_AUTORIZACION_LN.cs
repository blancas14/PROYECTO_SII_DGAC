using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_AUTORIZACION_LN
    {
        public List<T_GENM_AUTORIZACION> prd_pagina_autorizacion(string Id_Persona_juridica, string tipo_empresa, string tipo_usuario)
        {
            return new T_GENM_AUTORIZACION_DA().prd_pagina_autorizacion(Id_Persona_juridica, tipo_empresa, tipo_usuario);
        }
        public Dictionary<string, object> prd_inserta_autorizacion(T_GENM_AUTORIZACION oAutorizacion)
        {
            return new T_GENM_AUTORIZACION_DA().prd_inserta_autorizacion(oAutorizacion);
        }
        public Dictionary<string, object> prd_actualiza_autorizacion(T_GENM_AUTORIZACION oAutorizacion)
        {
            return new T_GENM_AUTORIZACION_DA().prd_actualiza_autorizacion(oAutorizacion);
        }
        public T_GENM_AUTORIZACION prd_detalle_autorizacion(T_GENM_AUTORIZACION oAutorizacion)
        {
            return new T_GENM_AUTORIZACION_DA().prd_detalle_autorizacion(oAutorizacion);
        }
        public Dictionary<string, object> prd_elimina_autorizacion(T_GENM_AUTORIZACION oAutorizacion)
        {
            return new T_GENM_AUTORIZACION_DA().prd_eliminar_autorizacion(oAutorizacion);
        }
        public List<T_GENM_AUTORIZACION> prd_pagina_historico(string Id_Persona)
        {
            return new T_GENM_AUTORIZACION_DA().prd_pagina_historico(Id_Persona);
        }
        public Dictionary<string, object> prd_insrt_gend_auto_tip_activi(T_GEND_AUTORIZAC_TIP_ACTIVIDAD o_TGEND_AUTO_TIP_ACTIV)
        {
            return new T_GENM_AUTORIZACION_DA().prd_insrt_gend_auto_tip_activi(o_TGEND_AUTO_TIP_ACTIV);
        }
        public string prd_select_gend_auto_tip_act(string Id_Autorizacion)
        {
            return new T_GENM_AUTORIZACION_DA().prd_select_gend_auto_tip_act(Id_Autorizacion);
        }
        public List<T_GENM_AUTORIZACION> prd_pagina_historicobyAut(string Id_Persona, string XAUTORIZACION)
        {
            return new T_GENM_AUTORIZACION_DA().prd_pagina_historicobyAut(Id_Persona, XAUTORIZACION);
        }
        public List<BETramitePVN> prd_pag_concepto_pago_online(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE,string OPERADOR, int page = 0, int pageSize = 10,int TipoAmbito = 0)
        {
            return new T_GENM_AUTORIZACION_DA().prd_pag_concepto_pago_online(FECHA_TRAMITE, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, TipoAmbito);
        }
        public List<BETramitePVN> PRD_LISTA_BANDEJA_TRAMITE_PVI(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10, int TipoAmbito = 0, string flgArchivado = "0")
        {
            return new T_GENM_AUTORIZACION_DA().PRD_LISTA_BANDEJA_TRAMITE_PVI(FECHA_TRAMITE, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, TipoAmbito, flgArchivado);
        }
        public List<BETramitePVN> PRD_LISTA_BANDEJA_HTRAMITE_PVI(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10, int TipoAmbito = 0)
        {
            return new T_GENM_AUTORIZACION_DA().PRD_LISTA_BANDEJA_HTRAMITE_PVI(NRO_PV, TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, TipoAmbito);
        }
        public List<BETramitePVN> prd_pag_Hconcepto_pago_online(string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE,string OPERADOR, int page = 0, int pageSize = 10, int TipoAmbito = 0)
        {
            return new T_GENM_AUTORIZACION_DA().prd_pag_Hconcepto_pago_online(TIPO_AUTORIZACION, NRO_TRAMITE, RAZON_SOCIAL, SOLICITANTE, OPERADOR, page, pageSize, TipoAmbito);
        }
    }
}
