using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_MAE_TIPO_DOC_TRAMITE_LN
    {
        public List<T_MAE_TIPO_DOC_TRAMITE> prd_sel_pag_Tipo_Doc_Tramite(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_DOC_TRAMITE_DA().prd_sel_pag_tipo_tramite(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_DOC_TRAMITE prd_det_Tipo_Doc_Tramite(T_MAE_TIPO_DOC_TRAMITE o_MAE_TIPO_DOC_TRAMITE)
        {
            return new T_MAE_TIPO_DOC_TRAMITE_DA().prd_det_tipo_tramite(o_MAE_TIPO_DOC_TRAMITE);
        }
        public Dictionary<string, object> prd_inserta_Tipo_Doc_Tramite(T_MAE_TIPO_DOC_TRAMITE o_MAE_TIPO_DOC_TRAMITE)
        {
            return new T_MAE_TIPO_DOC_TRAMITE_DA().prd_inserta_tipo_tramite(o_MAE_TIPO_DOC_TRAMITE);
        }
        public Dictionary<string, object> prd_actualiza_Tipo_Doc_Tramite(T_MAE_TIPO_DOC_TRAMITE o_MAE_TIPO_DOC_TRAMITE)
        {
            return new T_MAE_TIPO_DOC_TRAMITE_DA().prd_actualiza_tipo_tramite(o_MAE_TIPO_DOC_TRAMITE);
        }
        public List<T_MAE_TIPO_TRAMITE> prd_select_tipo_tramite()
        {
            return new T_MAE_TIPO_DOC_TRAMITE_DA().prd_select_tipo_tramite();
        }
    }
}
