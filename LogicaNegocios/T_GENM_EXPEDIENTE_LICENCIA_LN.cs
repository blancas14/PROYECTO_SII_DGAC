using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EXPEDIENTE_LICENCIA_LN
    {
        public Dictionary<string, object> prd_inserta_expediente(T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE)
        {
            return new T_GENM_EXPEDIENTE_LICENCIA_DA().prd_inserta_expediente(o_TGENM_EXPEDIENTE);
        }
        public List<T_MAE_TIPO_EXPEDIENTE_LIC> prd_select_expediente_licencia(string Id_Licencia)
        {
            return new T_GENM_EXPEDIENTE_LICENCIA_DA().prd_select_expediente_licencia(Id_Licencia);
        }
        public List<T_GENM_EXPEDIENTE_LICENCIA> prd_sel_pag_Expediente(string Id_Licencia, string Id_Tipo_Expediente, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_EXPEDIENTE_LICENCIA_DA().prd_sel_pag_Expediente(Id_Licencia, Id_Tipo_Expediente, NumPag, CantRegxPag);
        }
        public T_GENM_EXPEDIENTE_LICENCIA prd_detalle_Expediente(string XID_EXPEDIENTE_LICENCIA)
        {
            return new T_GENM_EXPEDIENTE_LICENCIA_DA().prd_detalle_Expediente(XID_EXPEDIENTE_LICENCIA);
        }
        public Dictionary<string, object> prd_Eliminar_Expediente(T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE)
        {
            return new T_GENM_EXPEDIENTE_LICENCIA_DA().prd_Eliminar_Expediente(o_TGENM_EXPEDIENTE);
        }
        public List<T_GENM_USUARIO> prd_select_usuario_expediente()
        {
            return new T_GENM_EXPEDIENTE_LICENCIA_DA().prd_select_usuario_expediente();
        }
        public List<T_GENM_EXPEDIENTE_LICENCIA> prd_Lista_Documentos_Migracion()
        {
            return new T_GENM_EXPEDIENTE_LICENCIA_DA().prd_Lista_Documentos_Migracion();
        }
     

    }
}
