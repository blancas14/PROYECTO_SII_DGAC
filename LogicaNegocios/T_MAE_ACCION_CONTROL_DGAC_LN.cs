using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ACCION_CONTROL_DGAC_LN
    {
        public T_MAE_ACCION_CONTROL_DGAC prd_det_accion_control(string xid_unidad_organica,string xid_unidad_accion)
        {
            return new T_MAE_ACCION_CONTROL_DA().prd_det_accion_control(xid_unidad_organica, xid_unidad_accion);
        }

        public List<T_MAE_ACCION_CONTROL_DGAC> Prd_sel_pag_AccionControlDGAC(string objDescripcion, int page, int pageSize)
        {
            return new T_MAE_ACCION_CONTROL_DA().Prd_sel_pag_AccionControlDGAC(objDescripcion, page, pageSize);
        }

        public T_MAE_ACCION_CONTROL_DGAC prd_det_AlertasJIAC(T_MAE_ACCION_CONTROL_DGAC o_MAE_COLOR_OJO)
        {
            return new T_MAE_ACCION_CONTROL_DA().prd_det_AlertasJIAC(o_MAE_COLOR_OJO);
        }
        public Dictionary<string, object> prd_actualiza_Disposicion(T_MAE_ACCION_CONTROL_DGAC objAccionControl)
        {
            return new T_MAE_ACCION_CONTROL_DA().prd_actualiza_Disposicion(objAccionControl);
        }

    }
}
