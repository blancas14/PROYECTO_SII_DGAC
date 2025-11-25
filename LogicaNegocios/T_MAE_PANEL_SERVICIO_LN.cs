using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_PANEL_SERVICIO_LN
    {
        public List<T_MAE_PANEL_SERVICIO> prd_pag_Servicios(int PAGE, int PAGESIZE, string DESCRIPCION)
        {
            return new T_MAE_PANEL_SERVICIO_DA().prd_pag_ListPanel(PAGE, PAGESIZE, DESCRIPCION);
        }

        public Dictionary<string, object> prd_Inserta_Panel(T_MAE_PANEL_SERVICIO o_MAE_PANEL_SERVICIO)
        {
            return new T_MAE_PANEL_SERVICIO_DA().prd_Inserta_Panel(o_MAE_PANEL_SERVICIO);
        }
        
        public Dictionary<string, object> prd_modificar_Panel(T_MAE_PANEL_SERVICIO o_MAE_PANEL_SERVICIO)
        {
            return new T_MAE_PANEL_SERVICIO_DA().prd_modificar_Panel(o_MAE_PANEL_SERVICIO);
        }

        public T_MAE_PANEL_SERVICIO prd_det_Panel(T_MAE_PANEL_SERVICIO o_MAE_PANEL_SERVICIO)
        {
            return new T_MAE_PANEL_SERVICIO_DA().prd_det_Panel(o_MAE_PANEL_SERVICIO);
        }
        
    }
}
