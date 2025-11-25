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
    public class T_GENM_OFICIO_MEDICO_LN
    {
        public List<T_GENM_OFICIO_MEDICO> prd_lista_oficio(string Id_Inspeccion)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_lista_oficio(Id_Inspeccion);
        }
        public Dictionary<string, object> prd_inserta_oficio_medico(T_GENM_OFICIO_MEDICO o_T_GENM_INSPECCION_MEDICO, XElement xReferenciaOficio)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_inserta_oficio_medico(o_T_GENM_INSPECCION_MEDICO, xReferenciaOficio);
        }

        public Dictionary<string, object> prd_actualiza_oficio_medico(T_GENM_OFICIO_MEDICO o_T_GENM_INSPECCION_MEDICO, XElement xReferenciaOficio)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_actualiza_oficio_medico(o_T_GENM_INSPECCION_MEDICO, xReferenciaOficio);
        }

        public List<T_GENM_OFICIO_MEDICO> prd_sel_pag_ver_oficios(string Index, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_sel_pag_ver_oficios(Index);
        }
        public T_GENM_OFICIO_MEDICO prd_sel_det_oficio_inspec(T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_sel_det_oficio_inspec(o_TGENM_OFICIO_INSPECCION);
        }
        public T_GENM_OFICIO_MEDICO prd_detalle_oficio_inspec(T_GENM_OFICIO_MEDICO o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_detalle_oficio_inspec(o_TGENM_OFICIO_INSPECCION);
        }
        public Dictionary<string, object> prd_update_flg_oficio(T_GENM_OFICIO_MEDICO o_Genm_Oficio_Inspeccion)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_update_flg_oficio(o_Genm_Oficio_Inspeccion);
        }
        public T_GENM_OFICIO_MEDICO prd_rpt_oficio_medico(string XID_OFICIO_MEDICO)
        {
            return new T_GENM_OFICIO_MEDICO_DA().prd_rpt_oficio_medico(XID_OFICIO_MEDICO);
        }
    }
}
