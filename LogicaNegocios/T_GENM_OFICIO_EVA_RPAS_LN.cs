using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_OFICIO_EVA_RPAS_LN
    {
        public Dictionary<string,object> PRD_INSERT_OFICIO_RPAS (T_GENM_OFICIO_EVA_RPAS obj)
        {
            return new T_GENM_OFICIO_EVA_RPAS_DA().PRD_INSERT_OFICIO_RPAS(obj);
        }
        public Dictionary<string,object> PRD_REMOVE_OFICIO(T_GENM_OFICIO_EVA_RPAS obj)
        {
            return new T_GENM_OFICIO_EVA_RPAS_DA().PRD_REMOVE_OFICIO(obj);
        }
        public Dictionary<string, object> PRD_UPDATE_NOM_OFICIO(T_GENM_OFICIO_EVA_RPAS obj)
        {
            return new T_GENM_OFICIO_EVA_RPAS_DA().PRD_UPDATE_NOM_OFICIO(obj);
        }
        public T_GENM_OFICIO_EVA_RPAS PRD_MSELECT_OFICIO_EVA_RPAS(T_GENM_OFICIO_EVA_RPAS objOficio)
        {
            return new T_GENM_OFICIO_EVA_RPAS_DA().PRD_MSELECT_OFICIO_EVA_RPAS(objOficio);
        }
        public T_GENM_OFICIO_EVA_RPAS PRD_SELECT_OFICIO_RPAS(T_GENM_OFICIO_EVA_RPAS objOficio)
        {
            return new T_GENM_OFICIO_EVA_RPAS_DA().PRD_SELECT_OFICIO_RPAS(objOficio);
        }
    }
}
