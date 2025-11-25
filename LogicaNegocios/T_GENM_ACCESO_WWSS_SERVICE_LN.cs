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
    public class T_GENM_ACCESO_WWSS_SERVICE_LN
    {
        public Dictionary<string, object> PRD_INSERTA_ACCESOS_USUARIO(T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE, XElement xEleService)
        {
            return new T_GENM_ACCESO_WWSS_SERVICE_DA().PRD_INSERTA_ACCESOS_USUARIO(o_GENM_ACCESO_WWSS_SERVICE, xEleService);
        }

        public List<T_GENM_ACCESO_WWSS_SERVICE> PRD_PAG_ACCESO_SERVICE(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_ACCESO_WWSS_SERVICE_DA().PRD_PAG_ACCESO_SERVICE(descripcion, NumPag, CantRegxPag);
        }

        public T_GENM_ACCESO_WWSS_SERVICE PRD_DET_ACCESO_WWSS_SERVICE (T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE)
        {
            return new T_GENM_ACCESO_WWSS_SERVICE_DA().PRD_DET_ACCESO_WWSS_SERVICE(o_GENM_ACCESO_WWSS_SERVICE);
        }

        public Dictionary<string, object> PRD_UPDATE_ACCESOS_USUARIO(T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE, XElement xEleService)
        {
            return new T_GENM_ACCESO_WWSS_SERVICE_DA().PRD_UPDATE_ACCESOS_USUARIO(o_GENM_ACCESO_WWSS_SERVICE, xEleService);
        }

        public Dictionary<string, object> PRD_DISABLED_ACCESO(T_GENM_ACCESO_WWSS_SERVICE obj)
        {
            return new T_GENM_ACCESO_WWSS_SERVICE_DA().PRD_DISABLED_ACCESO(obj);
        }
    }
}
