using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_FILE_PERMISO_AUT_LN
    {
        public T_GEND_FILE_PERMISO_AUT prd_detalle_documento(T_GEND_FILE_PERMISO_AUT o_Genm_Documento)
        {
            return new T_GEND_FILE_PERMISO_AUT_DA().prd_detalle_documento(o_Genm_Documento);
        }
    }
}
