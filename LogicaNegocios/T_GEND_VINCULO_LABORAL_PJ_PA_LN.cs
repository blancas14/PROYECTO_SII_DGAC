using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_VINCULO_LABORAL_PJ_PA_LN
    {

        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_sel_pag_Vinculo_Laboral(string Id_Personal_Aeronautico, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_sel_pag_Vinculo_Laboral(Id_Personal_Aeronautico, NumPag, CantRegxPag);
        }
        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_sel_pag_Vinculo_Laboral_Licencia(string Id_Personal_Aeronautico, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_sel_pag_Vinculo_Laboral_Licencia(Id_Personal_Aeronautico, NumPag, CantRegxPag);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_Persona_Juridica()
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_select_persona_juridica();
        }
        public Dictionary<string, object> prd_inserta_Vinculo_Laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_TGEND_VINCULO_LABORAL_PJ_PA)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_inserta_Vinculo_Laboral(o_TGEND_VINCULO_LABORAL_PJ_PA);
        }
        public T_GEND_VINCULO_LABORAL_PJ_PA prd_det_Vinculo_Laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_TGEND_VINCULO_LABORAL_PJ_PA)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_det_Vinculo_Laboral(o_TGEND_VINCULO_LABORAL_PJ_PA);
        }
        public Dictionary<string, object> prd_act_Vinculo_Laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_TGEND_VINCULO_LABORAL_PJ_PA)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_act_Vinculo_Laboral(o_TGEND_VINCULO_LABORAL_PJ_PA);
        }
        public T_GENM_PERSONAL_AERONAUTICO prd_dato_personal_Aeronautico(string Id_Personal_Aeronautico)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_dato_personal_Aeronautico(Id_Personal_Aeronautico);
        }

        public T_GEND_VINCULO_LABORAL_PJ_PA prd_det_vinculo_laboral(string XPERSONA_JURIDICA)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_det_vinculo_laboral(XPERSONA_JURIDICA);
        }

        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_pagina_vinculo_laboral(T_GEND_VINCULO_LABORAL_PJ_PA oT_Genm_Vinculo_Laboral, int page, int pageSize)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_pagina_vinculo_laboral(oT_Genm_Vinculo_Laboral, page, pageSize);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica_todos()
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_select_persona_juridica_todos();
        }

        public Dictionary<string, object> prd_EliminarVinculoLaboral(T_GEND_VINCULO_LABORAL_PJ_PA objVinculoLaboral)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_EliminarVinculoLaboral(objVinculoLaboral);
        }

        /*
        public Dictionary<string, object> prd_inserta_notificacion_contrato(NotificacionContratoPA oNotificacionContratoPA)
        {
            return new T_GEND_VINCULO_LABORAL_PJ_PA_DA().prd_inserta_notificacion_contrato(oNotificacionContratoPA);
        }
         * */
    }
}
