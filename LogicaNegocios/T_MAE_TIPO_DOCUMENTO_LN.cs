using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios 
{
    public class T_MAE_TIPO_DOCUMENTO_LN
    {
        public List<T_MAE_TIPO_DOCUMENTO> prd_pagina_tipo_documento(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_DOCUMENTO_DA().prd_pagina_tipo_documento(Filtro, NumPag, CantRegxPag);
        }

        public List<T_MAE_TIPO_DOCUMENTO> prd_pagina_tipo_documento_Activo(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_DOCUMENTO_DA().prd_pagina_tipo_documento_Activo(Filtro, NumPag, CantRegxPag);
        }

        public T_MAE_TIPO_DOCUMENTO prd_detalle_tipo_documento(T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO)
        {
            return new T_MAE_TIPO_DOCUMENTO_DA().prd_detalle_tipo_documento(o_TMAE_TIPODOCUMENTO);
        }
        public Dictionary<string, object> prd_inserta_tipo_documento(T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO)
        {
            return new T_MAE_TIPO_DOCUMENTO_DA().prd_inserta_tipo_documento(o_TMAE_TIPODOCUMENTO);
        }
        public Dictionary<string, object> prd_actualiza_tipo_documento(T_MAE_TIPO_DOCUMENTO o_TMAE_TIPODOCUMENTO)
        {
            return new T_MAE_TIPO_DOCUMENTO_DA().prd_actualiza_tipo_documento(o_TMAE_TIPODOCUMENTO);
        }
        public List<T_MAE_TIPO_DOCUMENTO> prd_select_tipo_docu_eval()
        {
            return new T_MAE_TIPO_DOCUMENTO_DA().prd_select_tipo_docu_eval();
        }
        public List<T_MAE_TIPO_DOCUMENTO> prd_cb_tipo_documento()
        {
            return new T_MAE_TIPO_DOCUMENTO_DA().prd_cb_tipo_documento();
        }
    }
}
