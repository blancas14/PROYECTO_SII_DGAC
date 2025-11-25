using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PERSONAL_AERONAUTICO_LN
    {
        public List<T_GENM_PERSONAL_AERONAUTICO> prd_pagina_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, int page, int pageSize)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_pagina_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO, page, pageSize);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_buscar_personal_aeronautico()
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_buscar_personal_aeronautico();
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_nuevo_personal_aeronautico()
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_nuevo_personal_aeronautico();
        }

        public Dictionary<string, object> prd_insertar_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_insertar_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO);
        }

        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(string NUMERO_DOCUMENTO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_detalle_persona_natural(NUMERO_DOCUMENTO);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_editar_personal_aeronautico(string XID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_editar_personal_aeronautico(XID_PERSONAL_AERONAUTICO);
        }

        public Dictionary<string, object> prd_modificar_personal_aeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_modificar_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO);
        }

        public Dictionary<string, object> prd_cambiar_nacionalidad(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_cambiar_nacionalidad(o_GENM_PERSONAL_AERONAUTICO);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_nacionalidad_extranjera(string XID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_nacionalidad_extranjera(XID_PERSONAL_AERONAUTICO);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_valida_persona_aeronautico(string XPERSONALAERONAUTICO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_valida_persona_aeronautico(XPERSONALAERONAUTICO);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_sel_rpt_licencia_hab(string XID_PERSONAL_AERONAUTICO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_empresa_aeronautica(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA, int page, int pageSize)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_pagina_empresa_aeronautica(o_GENM_PERSONA_JURIDICA, page, pageSize);
        }

        public T_GENM_LICENCIA prd_constancia_licencia(int ID_LICENCIA)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_constancia_licencia(ID_LICENCIA);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_sel_rpt_personal()
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_sel_rpt_personal();
        }

        public T_GENM_PERSONA_JURIDICA prd_sel_rpt_empresa_aeronautica(string XPERSONAJURIDICA)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_sel_rpt_empresa_aeronautica(XPERSONAJURIDICA);
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_buscar_per_aer_pj(string Id_Empresa)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_buscar_per_aer_pj(Id_Empresa);
        }

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_sel_pag_personal_aeronautico(string txtTipoDocumento, string txtNumeroDoc, string txtApellidos, string txtNombres, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_sel_pag_personal_aeronautico(txtTipoDocumento, txtNumeroDoc, txtApellidos, txtNombres, NumPag, CantRegxPag);
        }

        // ANGEL
        // 25-02-2021
        public T_GENM_PERSONAL_AERONAUTICO prd_view_personal_aeronautico(string NUMERO_DOCUMENTO)
        {
            return new T_GENM_PERSONAL_AERONAUTICO_DA().prd_view_personal_aeronautico(NUMERO_DOCUMENTO);
        }

        // HCANO
        // 00-00-2024
        // Usado en el webservice
        public T_GENM_PERSONAL_AERONAUTICO Prd_MSelect_PersonalAeronautico(int Id_Documento, string Id_TipoDocumento, string NumeroDocumento)
        {
            return new T_GENM_LICENCIA_DA().Prd_MSelect_PersonalAeronautico(Id_Documento, Id_TipoDocumento, NumeroDocumento);
        }
    }
}
