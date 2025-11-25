using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DOCUMENTO_DISCREPANCIA_LN
    {        
        public Dictionary<string, object> prd_insert_docum_discrepancias(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_insert_docum_discrepancias(o_TGENM_DOCUMENTO_DISCREPANCIA);
        }
        public Dictionary<string, object> prd_inserta_docuemnto_discrep(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_inserta_docuemnto_discrep(o_TGENM_DOCUMENTO_DISCREPANCIA);
        }
        public List<T_GENM_DOCUMENTO_DISCREPANCIA> prd_sel_pag_docu_discrep(string XID_INSPECCION, string XID_TIPO_DOCU_DISCREP, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_sel_pag_docu_discrep(XID_INSPECCION, XID_TIPO_DOCU_DISCREP, NumPag, CantRegxPag);
        }
        public List<T_GENM_DOCUMENTO_DISCREPANCIA> prd_sel_pag_docu_oficio(string XID_INSPECCION, string XNUMERO_OFICIO, string XID_TIPO_DOCU_DISCREP, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_sel_pag_docu_oficio(XID_INSPECCION, XNUMERO_OFICIO, XID_TIPO_DOCU_DISCREP, NumPag, CantRegxPag);
        }
        public int prd_select_valida_discrepancia(string XINSPECCION)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_select_valida_discrepancia(XINSPECCION);
        }
        public int prd_select_valida_doc_discrep(string XINSPECCION)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_select_valida_doc_discrep(XINSPECCION);
        }
        public List<T_GENM_DOCUMENTO_DISCREPANCIA> prd_select_docu_discrepancia(string XDOCUMENTO_DISCREPANCIA)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_select_docu_discrepancia(XDOCUMENTO_DISCREPANCIA);
        }
        public Dictionary<string, object> prd_actual_docu_discrepancia(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_actual_docu_discrepancia(o_TGENM_DOCUMENTO_DISCREPANCIA);
        }
        public Dictionary<string, object> prd_inserta_docu_discrep_base(T_GENM_DOCUMENTO_DISCREPANCIA o_TGENM_DOCUMENTO_DISCREPANCIA)
        {
            return new T_GENM_DOCUMENTO_DISCREPANCIA_DA().prd_inserta_docu_discrep_base(o_TGENM_DOCUMENTO_DISCREPANCIA);
        }
    }
}
