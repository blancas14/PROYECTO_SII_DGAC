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
    public class T_MAE_PROCESO_DGAC_LN
    {
        public List<T_MAE_PROCESO_DGAC> prd_pag_proceso(string In_Descripcion, int page = 0, int pageSize = 10)
        {
            return new T_MAE_PROCESO_DGAC_DA().prd_pag_proceso(In_Descripcion, page, pageSize);
        }        
        public Dictionary<string, object> prd_inserta_proceso(T_MAE_PROCESO_DGAC o_TMAE_PROCESO_DGAC)
        {
            return new T_MAE_PROCESO_DGAC_DA().prd_inserta_proceso(o_TMAE_PROCESO_DGAC);
        }
        public Dictionary<string, object> prd_actualiza_proceso(T_MAE_PROCESO_DGAC o_TMAE_PROCESO_DGAC)
        {
            return new T_MAE_PROCESO_DGAC_DA().prd_actualiza_proceso(o_TMAE_PROCESO_DGAC);
        }
        public T_MAE_PROCESO_DGAC prd_detalle_proceso(T_MAE_PROCESO_DGAC o_TMAE_PROCESO_DGAC)
        {
            return new T_MAE_PROCESO_DGAC_DA().prd_detalle_proceso(o_TMAE_PROCESO_DGAC);
        }
        public Dictionary<string, object> prd_inserta_detalle_proceso(T_GEND_CORREO_PROCESO_DGAC o_Correo, XElement xCorreo)
        {
            return new T_MAE_PROCESO_DGAC_DA().prd_inserta_detalle_proceso(o_Correo, xCorreo);
        }
        
    }
}
