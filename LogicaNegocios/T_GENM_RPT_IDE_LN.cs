using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RPT_IDE_LN
    {
        public BEReporteIDE prd_rpt_filtro()
        {
            return new T_GENM_RPT_IDE_DA().prd_rpt_filtro();
        }

        public BEReporteIDE prd_rpt_filtro_ext(int Id_Instructor)
        {
            return new T_GENM_RPT_IDE_DA().prd_rpt_filtro_ext(Id_Instructor);
        }
        public BEReporteIDE prd_rpt_dashboard_one(string Id_Ano, string Id_Mes, string Id_Persona_Juridica, string Id_Persona_Natural, string Id_Tipo_Chequeo, string Id_Tipo_Evaluacion, string Id_Estado, string Id_Modelo_Aeronave, string Id_Instructor)
        {
            return new T_GENM_RPT_IDE_DA().prd_rpt_dashboard_one(Id_Ano, Id_Mes, Id_Persona_Juridica, Id_Persona_Natural, Id_Tipo_Chequeo, Id_Tipo_Evaluacion, Id_Estado, Id_Modelo_Aeronave, Id_Instructor);
        }
    }
}
