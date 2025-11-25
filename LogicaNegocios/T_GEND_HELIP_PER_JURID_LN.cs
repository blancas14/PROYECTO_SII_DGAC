using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    /* Desarrollador: Cristhian Huangal
    * Fecha: 25/04/2016
    * Metodos de capa de negocio para la tabla T_GEND_HELIP_PER_JURID
    */
    public class T_GEND_HELIP_PER_JURID_LN
    {
        /* Desarrollador: Cristhian Huangal
        * Fecha: 25/04/2016
        * Metodos de que lista los helipuerto de cada empresa
        */
        public List<T_GEND_HELIP_PER_JURID> prd_empresas_x_helipuerto(string PersonaJuridica)
        {
            return new T_GEND_HELIP_PER_JURID_DA().prd_empresas_x_helipuerto(PersonaJuridica);
        }
        /* Desarrollador: Cristhian Huangal
        * Fecha: 25/04/2016
        * Metodos de acceso a datos para validar xml en el registro de los helipuertos y las empresas
        */
        public Dictionary<string, object> prd_inserta_heliperjurid_xml(XElement xEleHeliPerJurid)
        {
            return new T_GEND_HELIP_PER_JURID_DA().prd_inserta_heliperjurid_xml(xEleHeliPerJurid);
        }
        public Dictionary<string, object> prd_inserta_helip_per_jur(T_GEND_HELIP_PER_JURID o_TGEND_HELIP_PER_JURID)
        {
            return new T_GEND_HELIP_PER_JURID_DA().prd_inserta_helip_per_jur(o_TGEND_HELIP_PER_JURID);
        }
        public Dictionary<string, object> prd_actualiza_helip_per_jur(T_GEND_HELIP_PER_JURID o_TGEND_HELIP_PER_JURID)
        {
            return new T_GEND_HELIP_PER_JURID_DA().prd_actualiza_helip_per_jur(o_TGEND_HELIP_PER_JURID);
        }
    }
}
