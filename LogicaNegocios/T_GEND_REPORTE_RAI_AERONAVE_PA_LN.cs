using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GEND_REPORTE_RAI_AERONAVE_PA_LN
    {
        public Dictionary<string, object> prd_Inserta_Notificacion_Rai(T_GEND_REPORTE_RAI_AERONAVE_PA objReporteRai, XElement xEleInspectorRai)
        {
            return new T_GEND_REPORTE_RAI_AERONAVE_PA_DA().prd_Inserta_Notificacion_Rai(objReporteRai, xEleInspectorRai);
        }
        public Dictionary<string, object> prd_Inserta_NotiAlerta_RAI(T_GEND_REPORTE_RAI_AERONAVE_PA objReporteRai)
        {
            return new T_GEND_REPORTE_RAI_AERONAVE_PA_DA().prd_Inserta_NotiAlerta_RAI(objReporteRai);
        }
        public List<T_GEND_REPORTE_RAI_AERONAVE_PA> prd_sel_pag_Notificacion_Rai(string objDesde, string objHasta, Boolean obj_Valor, int page=1, int pageSize=20)
        {
            return new T_GEND_REPORTE_RAI_AERONAVE_PA_DA().prd_sel_pag_Notificacion_Rai(objDesde, objHasta, obj_Valor, page, pageSize);
        }

    }
}
