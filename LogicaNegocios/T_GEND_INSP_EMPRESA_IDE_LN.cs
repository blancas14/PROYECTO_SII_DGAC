using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_INSP_EMPRESA_IDE_LN
    {
        public List<T_GEND_INSP_EMPRESA_IDE> prd_pagina_usuario_ide(string Id_Persona_Natural, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_INSP_EMPRESA_IDE_DA().prd_pagina_usuario_ide(Id_Persona_Natural, NumPag, CantRegxPag);
        }
        public List<T_GEND_INSP_EMPRESA_IDE> prd_detalle_usuario_ide(string Index)
        {
            return new T_GEND_INSP_EMPRESA_IDE_DA().prd_detalle_usuario_ide(Index);
        }

    }
}
