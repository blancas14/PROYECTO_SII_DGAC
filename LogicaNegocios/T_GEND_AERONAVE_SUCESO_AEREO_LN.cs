using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_AERONAVE_SUCESO_AEREO_LN
    {
        public T_GEND_AERONAVE_SUCESO_AEREO prd_get_aeronave_suceso(string MATRICULA)
        {
            return new T_GEND_AERONAVE_SUCESO_AEREO_DA().prd_get_aeronave_suceso(MATRICULA);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica()
        {
            return new T_GEND_AERONAVE_SUCESO_AEREO_DA().prd_select_persona_juridica();
        }

        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_matricula_suceso()
        {
            return new T_GEND_AERONAVE_SUCESO_AEREO_DA().prd_select_matricula_suceso();
        }

        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_propietario_aeronave_suceso()
        {
            return new T_GEND_AERONAVE_SUCESO_AEREO_DA().prd_select_propietario_aeronave_suceso();
        }

        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_fabricante_suceso()
        {
            return new T_GEND_AERONAVE_SUCESO_AEREO_DA().prd_select_fabricante_suceso();
        }

        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_modelo_suceso()
        {
            return new T_GEND_AERONAVE_SUCESO_AEREO_DA().prd_select_modelo_suceso();
        }
    }
}
