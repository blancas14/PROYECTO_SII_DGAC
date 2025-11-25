using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_PV_SITUACION_PERMISO_LN
    {
        public List<T_MAE_PV_SITUACION_PERMISO> Prd_Pagina_Situacion_Permiso(string DESCRIPCION = "", int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_PV_SITUACION_PERMISO_DA().Prd_Pagina_Situacion_Permiso(DESCRIPCION, NumPag,CantRegxPag);
        }
        public List<T_MAE_PV_SITUACION_PERMISO> Prd_Select_Situacion_Permiso_Derivacion()
        {
            return new T_MAE_PV_SITUACION_PERMISO_DA().Prd_Select_Situacion_Permiso_Derivacion();
        }
        public T_MAE_PV_SITUACION_PERMISO Prd_Detalle_Situacion_Permiso(string XID_PV_SITUACION_PERMISO)
        {
            return new T_MAE_PV_SITUACION_PERMISO_DA().Prd_Detalle_Situacion_Permiso(XID_PV_SITUACION_PERMISO);
        }
        public Dictionary<string, object> Prd_Actualiza_Situacion_Permiso(T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO)
        {
            return new T_MAE_PV_SITUACION_PERMISO_DA().Prd_Actualiza_Situacion_Permiso(o_MAE_PV_SITUACION_PERMISO);
        }
    }
}
