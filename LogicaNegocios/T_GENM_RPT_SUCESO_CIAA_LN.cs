using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RPT_SUCESO_CIAA_LN
    {        
        public BEReporteSucesoCIAA prd_rpt_filtro()
        {
            return new T_GENM_RPT_SUCESO_CIAA_DA().prd_rpt_filtro();
        }

        public BEReporteSucesoCIAA prd_rpt_dashboard_one(string Id_Ano, string Id_Fase_Vuelo, string Id_Tipo_Operacion, string Id_Peso_Aeronave, string Id_Departamento, string Id_Mes, string Id_Clasificacion, string Id_Categoria)
        {
            return new T_GENM_RPT_SUCESO_CIAA_DA().prd_rpt_dashboard_one(Id_Ano, Id_Fase_Vuelo, Id_Tipo_Operacion, Id_Peso_Aeronave, Id_Departamento, Id_Mes, Id_Clasificacion, Id_Categoria);
        }
        
    }
}
