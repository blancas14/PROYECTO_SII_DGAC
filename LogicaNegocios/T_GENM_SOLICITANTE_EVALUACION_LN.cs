using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SOLICITANTE_EVALUACION_LN
    {
        public List<T_GENM_SOLICITANTE_EVALUACION> prd_listar_solicitud_eval(int PAGE, int PAGESIZE, string NOMBRE_COMPLETO, string NRO_DOCUMENTO)
        {
            return new T_GENM_SOLICITANTE_EVALUACION_DA().prd_listar_solicitud_eval(PAGE, PAGESIZE, NOMBRE_COMPLETO, NRO_DOCUMENTO);
        }

        public List<T_GENM_SOLICITANTE_EVALUACION> prd_listar_derivados_eval(int PAGE, int PAGESIZE, string NOMBRE_COMPLETO, string NRO_DOCUMENTO, int Id_Coordinacion_Tecnica, int Id_Cargo, int Id_Inspector)
        {
            return new T_GENM_SOLICITANTE_EVALUACION_DA().prd_listar_derivados_eval(PAGE, PAGESIZE, NOMBRE_COMPLETO, NRO_DOCUMENTO, Id_Coordinacion_Tecnica, Id_Cargo, Id_Inspector);
        }

    }
}
