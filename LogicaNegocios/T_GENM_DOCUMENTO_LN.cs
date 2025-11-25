using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DOCUMENTO_LN
    {
        public List<T_GENM_PERFIL> prd_pagina_perfil(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PERFIL_DA().prd_pagina_perfil(Filtro, NumPag, CantRegxPag);
        }
        public T_GENM_DOCUMENTO prd_detalle_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            return new T_GENM_DOCUMENTO_DA().prd_detalle_documento(o_Genm_Documento);
        }
        public Dictionary<string, object> prd_inserta_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            return new T_GENM_DOCUMENTO_DA().prd_inserta_documento(o_Genm_Documento);
        }
        public Dictionary<string, object> prd_actualiza_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            return new T_GENM_DOCUMENTO_DA().prd_actualiza_documento(o_Genm_Documento);
        }
        public List<T_GENM_DOCUMENTO> prd_lista_documento(int Id_Direccion_Mtc, int Id_Coordinacion_Tecnica, int Id_Giro, int Id_Persona_Juridica)
        {
            return new T_GENM_DOCUMENTO_DA().prd_lista_documento(Id_Direccion_Mtc, Id_Coordinacion_Tecnica, Id_Giro, Id_Persona_Juridica);
        }
        public Dictionary<string, object> prd_eliminar_documento(T_GENM_DOCUMENTO o_Genm_Documento)
        {
            return new T_GENM_DOCUMENTO_DA().prd_eliminar_documento(o_Genm_Documento);
        }

        #region 14/10/2015
        #endregion
        public List<T_GENM_DIRECCION_MTC> prd_select_direccion()
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_direcciones_mtc();
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion_tecnicas(int ID_DIRECCION_MTC)
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_coordinacion_tecnicas(ID_DIRECCION_MTC);
        }

        public List<T_GENM_GIRO> prd_select_giros(int ID_GIRO)
        {
            return new T_GENM_DOCUMENTO_DA().prd_select_giros(ID_GIRO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_search_persona_juridica(string RAZON_SOCIAL)
        {
            return new T_GENM_DOCUMENTO_DA().prd_search_persona_juridica(RAZON_SOCIAL);
        }

        public List<T_GENM_DOCUMENTO> prd_pagina_documento(int NumPag, int CantRegxPag, string NOMENCLATURA, string PERSONA_JURIDICA_RZ, int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO)
        {
            return new T_GENM_DOCUMENTO_DA().prd_pagina_documento(NumPag, CantRegxPag, NOMENCLATURA, PERSONA_JURIDICA_RZ, ID_DIRECCION_MTC, ID_COORDINACION_TECNICA, ID_GIRO);
        }

        #region 19/102015
        #endregion
        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_persona_juridica(int NumPag, int CantRegxPag, string PERSONA_JURIDICA_RZ, int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO)
        {
            return new T_GENM_DOCUMENTO_DA().prd_pagina_persona_juridica(NumPag, CantRegxPag, PERSONA_JURIDICA_RZ, ID_DIRECCION_MTC, ID_COORDINACION_TECNICA, ID_GIRO);
        }

        public List<T_GENM_DOCUMENTO> prd_pagina_documento2(int NumPag, int CantRegxPag, int FASE_DOCUMENTO, int ID_PERSONA_JURIDICA, int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO)
        {
            return new T_GENM_DOCUMENTO_DA().prd_pagina_documento2(NumPag, CantRegxPag, FASE_DOCUMENTO, ID_PERSONA_JURIDICA, ID_DIRECCION_MTC, ID_COORDINACION_TECNICA, ID_GIRO);
        }
    }
}
