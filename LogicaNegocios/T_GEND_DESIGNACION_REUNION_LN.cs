using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_DESIGNACION_REUNION_LN
    {
        public Dictionary<string, object> prd_Save_Designacion (T_GEND_DESIGNACION_REUNION obj_Designacion)
        {
            return new T_GEND_DESIGNACION_REUNION_DA().prd_Save_Designacion(obj_Designacion);
        }

        public List<T_GEND_DESIGNACION_REUNION> prd_ListaActividadesJPC(T_GEND_DESIGNACION_REUNION obj_Designacion, string xid_situacion, int page, int pageSize)
        {
            return new T_GEND_DESIGNACION_REUNION_DA().prd_ListaActividadesJPC(obj_Designacion, xid_situacion, page, pageSize);
        }

        public Dictionary<string, object> prd_RecepcionaActividad(T_GEND_DESIGNACION_REUNION obj_Designacion)
        {
            return new T_GEND_DESIGNACION_REUNION_DA().prd_RecepcionaActividad(obj_Designacion);
        }

        public Dictionary<string, object> prd_Datos_Correo(T_GEND_DESIGNACION_REUNION obj_Designacion)
        {
            return new T_GEND_DESIGNACION_REUNION_DA().prd_Datos_Correo(obj_Designacion);
        }
    }
}
