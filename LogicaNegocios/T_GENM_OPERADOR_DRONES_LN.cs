using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_OPERADOR_DRONES_LN
    {
        public List<T_GENM_OPERADOR_DRONES> prd_sel_pag_Operador_Drones(string Nombres, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_sel_pag_Operador_Drones(Nombres, NumPag, CantRegxPag);
        }
        public T_GENM_OPERADOR_DRONES prd_det_operador_drone(T_GENM_OPERADOR_DRONES o_TGENM_OPERADOR_DRONE)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_det_operador_drone(o_TGENM_OPERADOR_DRONE);
        }
        public Dictionary<string, object> prd_actualiza_Operador(T_GENM_OPERADOR_DRONES o_Operadpor)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_actualiza_Operador(o_Operadpor);
        }
        public Dictionary<string, object> prd_inserta_Operador(T_GENM_OPERADOR_DRONES o_Operadpor)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_inserta_Operador(o_Operadpor);
        }
        public List<T_GENM_ACREDITACION_DRONES> prd_sel_pag_Acreditacion_Drones(string Nombres, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_sel_pag_Acreditacion_Drones(Nombres, NumPag, CantRegxPag);
        }
        public List<T_GENM_OPERADOR_DRONES> prd_sel_cb_Operador_Drones()
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_sel_cb_Operador_Drones();
        }
        public Dictionary<string, object> prd_inserta_Acreditacion(T_GENM_ACREDITACION_DRONES o_Acreditacion)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_inserta_Acreditacion(o_Acreditacion);
        }
        public T_GENM_ACREDITACION_DRONES prd_det_acreditacion_drone(T_GENM_ACREDITACION_DRONES o_TGENM_ACREDITACION_DRONE)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_det_acreditacion_drone(o_TGENM_ACREDITACION_DRONE);
        }
        public Dictionary<string, object> prd_actualiza_Acreditacion(T_GENM_ACREDITACION_DRONES o_Acreditacion)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_actualiza_Acreditacion(o_Acreditacion);
        }

        public Dictionary<string, object> prd_eliminar_Operador(T_GENM_OPERADOR_DRONES objOperador)
        {
            return new T_GENM_OPERADOR_DRONES_DA().prd_eliminar_Operador(objOperador);
        }
    }
}
