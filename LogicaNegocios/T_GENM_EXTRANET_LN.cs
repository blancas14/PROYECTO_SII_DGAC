using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_EXTRANET_LN
    {
        public List<T_GENM_PERSONAL_AERONAUTICO> prd_pagina_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, int page, int pageSize)
        {
            return new T_GENM_EXTRANET_DA().prd_pagina_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO, page, pageSize);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_sel_rpt_licencia_hab(string XID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_EXTRANET_DA().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
        }
        /*
        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_sel_pag_vinculo_laboral(T_GEND_VINCULO_LABORAL_PJ_PA o_GEND_VINCULO_LABORAL_PJ_PA, int page, int pageSize)
        {
            return new T_GENM_EXTRANET_DA().prd_sel_pag_vinculo_laboral(o_GEND_VINCULO_LABORAL_PJ_PA, page, pageSize);
        }
         * */
    }
}
