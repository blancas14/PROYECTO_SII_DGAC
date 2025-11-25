using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_REFERENCIA_OFICIO_DIRIG_LN
    {
        public Dictionary<string, object> prd_inserta_refe_ofic_dirigido(T_GEND_REFERENCIA_OFICIO_DIRIG o_TGEND_REFERENCIA_OFICIO_DIRIG)
        {
            return new T_GEND_REFERENCIA_OFICIO_DIRIG_DA().prd_inserta_refe_ofic_dirigido(o_TGEND_REFERENCIA_OFICIO_DIRIG);
        }
        public Dictionary<string, object> prd_actual_refer_oficio_dirig(T_GEND_REFERENCIA_OFICIO_DIRIG o_TGEND_REFERENCIA_OFICIO_DIRIG)
        {
            return new T_GEND_REFERENCIA_OFICIO_DIRIG_DA().prd_actual_refer_oficio_dirig(o_TGEND_REFERENCIA_OFICIO_DIRIG);
        }
        public Dictionary<string, object> prd_actual_estado_ofi_dirig(T_GEND_REFERENCIA_OFICIO_DIRIG o_TGEND_REFERENCIA_OFICIO_DIRIG)
        {
            return new T_GEND_REFERENCIA_OFICIO_DIRIG_DA().prd_actual_estado_ofi_dirig(o_TGEND_REFERENCIA_OFICIO_DIRIG);
        }
    }
}
