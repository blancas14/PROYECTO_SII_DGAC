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
    public class T_GENM_DISCREPANCIA_LN
    {
        public T_GENM_DISCREPANCIA prd_det_discr_sel(string XID_DISCREPANCIA)
        {
            return new T_GENM_DICREPANCIA_DA().prd_det_discr_sel(XID_DISCREPANCIA);
        }
        public Dictionary<string, object> prd_inserta_Discrepancia(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_inserta_Discrepancia(oDiscrepancia);
        }
        public Dictionary<string, object> prd_actualiza_discrepancia(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_actualiza_discrepancia(oDiscrepancia);
        }
        public Dictionary<string, object> prd_actual_estado_discrepancia(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_actual_estado_discrepancia(oDiscrepancia);
        }

        public Dictionary<string, object> prd_inserta_discrepancia_lista(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_inserta_discrepancia_lista(oDiscrepancia);
        }

        public Dictionary<string, object> prd_update_discrepancia_lista(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_update_discrepancia_lista(oDiscrepancia);
        }

        public T_GENM_DISCREPANCIA prd_get_datos_discrepancia(string Id_Actividad)
        {
            return new T_GENM_DICREPANCIA_DA().prd_get_datos_discrepancia(Id_Actividad);
        }
        public string prd_valida_oficio(string In_Flag, string Index)
        {
            return new T_GENM_DICREPANCIA_DA().prd_valida_oficio(In_Flag, Index);
        }

        public T_GENM_DISCREPANCIA prd_editar_discrep_lista_dsa(string XID_DISCREPANCIA)
        {
            return new T_GENM_DICREPANCIA_DA().prd_editar_discrep_lista_dsa(XID_DISCREPANCIA);
        }

        public Dictionary<string, object> prd_update_lista_discrep(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_update_lista_discrep(oDiscrepancia);
        }

        public T_GENM_DISCREPANCIA prd_get_discrep_no_prog(int Id_Coordinaicon_Tecnica, int Id_Persona_Juridica)
        {
            return new T_GENM_DICREPANCIA_DA().prd_get_discrep_no_prog(Id_Coordinaicon_Tecnica, Id_Persona_Juridica);
        }
        public Dictionary<string, object> prd_inserta_observacion(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_inserta_observacion(oDiscrepancia);
        }
        public Dictionary<string, object> prd_actualiza_observacion(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_actualiza_observacion(oDiscrepancia);
        }
        public T_GENM_DISCREPANCIA prd_get_observacion(string Index)
        {
            return new T_GENM_DICREPANCIA_DA().prd_get_observacion(Index);
        }
        public Dictionary<string, object> prd_borrar_discrepancia(T_GENM_DISCREPANCIA oDiscrepancia)
        {
            return new T_GENM_DICREPANCIA_DA().prd_borrar_discrepancia(oDiscrepancia);
        }
    }
}
