using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_HDERIVACION_PERMISO_AUT_LN
    {
        public Dictionary<string, object> PRD_INSERTA_COLABORACION(T_GEND_HDERIVACION_PERMISO_AUT o_Genm_Atencion)
        {
            return new T_GEND_HDERIVACION_PERMISO_AUT_DA().PRD_INSERTA_COLABORACION(o_Genm_Atencion);
        }
        public Dictionary<string, object> PRD_DELETE_COLABORACION(T_GEND_HDERIVACION_PERMISO_AUT o_Genm_Atencion)
        {
            return new T_GEND_HDERIVACION_PERMISO_AUT_DA().PRD_DELETE_COLABORACION(o_Genm_Atencion);
        }

        public T_GEND_HDERIVACION_PERMISO_AUT PRD_MSELECT_COLABORACION_AUT(T_GEND_HDERIVACION_PERMISO_AUT o_GEND_HDERIVACION_PERMISO_AUT)
        {
            return new T_GEND_HDERIVACION_PERMISO_AUT_DA().PRD_MSELECT_COLABORACION_AUT(o_GEND_HDERIVACION_PERMISO_AUT);
        }
    }
}
