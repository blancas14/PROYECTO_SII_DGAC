using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ARCHIVO_DISCUS_SLOT_LN
    {
        public T_GEND_ARCHIVO_DISCUS_SLOT prd_det_file_discusion(string Index)
        {
            return new T_GEND_ARCHIVO_DISCUS_SLOT_DA().prd_det_file_discusion(Index);
        }
    }
}
