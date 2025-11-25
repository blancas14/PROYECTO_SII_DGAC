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
    public class T_GENM_OBSERVACION_CIAA_LN
    {
        public Dictionary<string, object> prd_inserta_obs_ciaa(T_GENM_OBSERVACION_CIAA o_Osbervacion, XElement xEleArchivo)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_inserta_obs_ciaa(o_Osbervacion, xEleArchivo);
        }
        public T_GENM_OBSERVACION_CIAA prd_get_obs_ciaa(string Index)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_get_obs_ciaa(Index);
        }
        public List<T_GENM_OBSERVACION_CIAA> prd_select_obs_ciaa(string Index)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_select_obs_ciaa(Index);
        }
        public Dictionary<string, object> prd_update_obs_ciaa(T_GENM_OBSERVACION_CIAA o_Osbervacion, XElement xEleArchivo)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_update_obs_ciaa(o_Osbervacion, xEleArchivo);
        }

        public bool prd_recepcion_obs_ciaa(string Id_Suceso_Aereo)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_recepcion_obs_ciaa(Id_Suceso_Aereo);
        }

        public bool prd_get_paso(string Id_Suceso_Aereo)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_get_paso(Id_Suceso_Aereo);
        }

        public int prd_get_envio(string Id_Suceso_Aereo)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_get_envio(Id_Suceso_Aereo);
        }

        public string prd_get_email(string Id_Suceso_Aereo)
        {
            return new T_GENM_OBSERVACION_CIAA_DA().prd_get_email(Id_Suceso_Aereo);
        }
    }
}
