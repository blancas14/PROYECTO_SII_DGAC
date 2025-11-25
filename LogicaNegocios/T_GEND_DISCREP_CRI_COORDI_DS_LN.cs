using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_DISCREP_CRI_COORDI_DS_LN
    {
        public List<T_GEND_DISCREP_CRI_COORDI_DS> prd_sel_pag_criti_coordi_ds(string txtCoordinacionTecnica, string txtCriticidad, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_DISCREP_CRI_COORDI_DS_DA().prd_sel_pag_criti_coordi_ds(txtCoordinacionTecnica, txtCriticidad, NumPag, CantRegxPag);
        }
        public T_GEND_DISCREP_CRI_COORDI_DS prd_select_criti_coordi_ds(T_GEND_DISCREP_CRI_COORDI_DS o_TGEND_DISCREP_CRI_COORDI_DS)
        {
            return new T_GEND_DISCREP_CRI_COORDI_DS_DA().prd_select_criti_coordi_ds(o_TGEND_DISCREP_CRI_COORDI_DS);
        }
        public Dictionary<string, object> prd_inserta_criti_coordi_ds(T_GEND_DISCREP_CRI_COORDI_DS o_TGEND_DISCREP_CRI_COORDI_DS)
        {
            return new T_GEND_DISCREP_CRI_COORDI_DS_DA().prd_inserta_criti_coordi_ds(o_TGEND_DISCREP_CRI_COORDI_DS);
        }
        public Dictionary<string, object> prd_actua_criti_coordi_ds(T_GEND_DISCREP_CRI_COORDI_DS o_TGEND_DISCREP_CRI_COORDI_DS)
        {
            return new T_GEND_DISCREP_CRI_COORDI_DS_DA().prd_actua_criti_coordi_ds(o_TGEND_DISCREP_CRI_COORDI_DS);
        }

    }
}
