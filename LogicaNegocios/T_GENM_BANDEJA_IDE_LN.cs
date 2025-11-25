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
    public class T_GENM_BANDEJA_IDE_LN
    {
        public List<T_GENM_BANDEJA_IDE> prd_pagina_persona_ide(string nombre_completo, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_BANDEJA_IDE_DA().prd_pagina_persona_ide(nombre_completo, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_persona_ide(BERegistrarUsuarioIDE o_Usuario)
        {
            return new T_GENM_BANDEJA_IDE_DA().prd_inserta_persona_ide(o_Usuario);
        }
        public Dictionary<string, object> prd_inserta_usuario_ide(BERegistrarUsuarioIDE o_Usuario, XElement xEleAcceso)
        {
            return new T_GENM_BANDEJA_IDE_DA().prd_inserta_usuario_ide(o_Usuario, xEleAcceso);
        }
        public Dictionary<string, object> prd_update_usuario_ide(BERegistrarUsuarioIDE o_Usuario, XElement xEleAcceso)
        {
            return new T_GENM_BANDEJA_IDE_DA().prd_update_usuario_ide(o_Usuario, xEleAcceso);
        }

        public T_GENM_PERSONA_NATURAL prd_detalle_persona_ide(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            return new T_GENM_PERSONA_NATURAL_DA().prd_detalle_persona_ide(o_Genm_Persona_natural);
        }

        public Dictionary<string, object> prd_baja_usuario_ide(BERegistrarUsuarioIDE o_Usuario)
        {
            return new T_GENM_BANDEJA_IDE_DA().prd_baja_usuario_ide(o_Usuario);
        }
        public List<T_GENM_BANDEJA_IDE> prd_rpt_user_ide()
        {
            return new T_GENM_BANDEJA_IDE_DA().prd_rpt_user_ide();
        }

    }
}
