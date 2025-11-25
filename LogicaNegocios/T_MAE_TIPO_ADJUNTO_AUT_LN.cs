using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ADJUNTO_AUT_LN
    {
        public List<T_MAE_TIPO_ADJUNTO_AUT> PRD_SEL_PAG_TIPO_ADJUNTO_AUT(string DESCRIPCION, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_ADJUNTO_AUT_DA().PRD_SEL_PAG_TIPO_ADJUNTO_AUT(DESCRIPCION, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> PRD_INSERT_TIPO_ADJUNTO_AUT(T_MAE_TIPO_ADJUNTO_AUT o_tipo_audjunto)
        {
            return new T_MAE_TIPO_ADJUNTO_AUT_DA().PRD_INSERT_TIPO_ADJUNTO_AUT(o_tipo_audjunto);
        }
        public T_MAE_TIPO_ADJUNTO_AUT PRD_MSELECT_TIPO_ADJ_AUT(T_MAE_TIPO_ADJUNTO_AUT obj_TipoAdjunto)
        {
            return new T_MAE_TIPO_ADJUNTO_AUT_DA().PRD_MSELECT_TIPO_ADJ_AUT(obj_TipoAdjunto);
        }
    }
}
