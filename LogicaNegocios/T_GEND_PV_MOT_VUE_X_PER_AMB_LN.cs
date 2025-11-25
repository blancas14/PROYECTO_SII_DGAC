using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_PV_MOT_VUE_X_PER_AMB_LN
    {
        public List<T_GEND_PV_MOT_VUE_X_PER_AMB> Prd_Obtener_Motivo_Permiso_WCF(string idPermisoAmbito)
        {
            return new T_GEND_PV_MOT_VUE_X_PER_AMB_DA().Prd_Obtener_Motivo_Permiso_WCF(idPermisoAmbito);
        }
        public List<T_GEND_PV_MOT_VUE_X_PER_AMB> Prd_Pagina_Motivo_Vuelo_X_Permiso_Ambito(string cbxAmbito, string cbxAutorizacion, string cbxMotivoVuelo, int NumPag, int CantRegxPagina)
        {
            return new T_GEND_PV_MOT_VUE_X_PER_AMB_DA().Prd_Pagina_Motivo_Vuelo_X_Permiso_Ambito(cbxAmbito, cbxAutorizacion, cbxMotivoVuelo, NumPag, CantRegxPagina);
        }
        public T_GEND_PV_MOT_VUE_X_PER_AMB Prd_Detalle_Motivo_Vuelo_X_Permiso_Ambito(T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB)
        {
            return new T_GEND_PV_MOT_VUE_X_PER_AMB_DA().Prd_Detalle_Motivo_Vuelo_X_Permiso_Ambito(o_GEND_PV_MOT_VUE_X_PER_AMB);
        }
        public Dictionary<string, object> Prd_Inserta_Motivo_Vuelo_X_Permiso_Ambito(T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB)
        {
            return new T_GEND_PV_MOT_VUE_X_PER_AMB_DA().Prd_Inserta_Motivo_Vuelo_X_Permiso_Ambito(o_GEND_PV_MOT_VUE_X_PER_AMB);
        }
        public Dictionary<string, object> Prd_Actualiza_Motivo_Vuelo_X_Permiso_Ambito(T_GEND_PV_MOT_VUE_X_PER_AMB o_GEND_PV_MOT_VUE_X_PER_AMB)
        {
            return new T_GEND_PV_MOT_VUE_X_PER_AMB_DA().Prd_Actualiza_Motivo_Vuelo_X_Permiso_Ambito(o_GEND_PV_MOT_VUE_X_PER_AMB);
        }
    }
}
