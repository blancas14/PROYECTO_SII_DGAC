using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GEND_PV_PREVALIDAR_FILE_LN
    {
        public List<T_GEND_PV_PREVALIDAR_FILE> Prd_Trazabilidad_File_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_PV_PREVALIDAR_FILE_DA().Prd_Trazabilidad_File_Pv(o_BEPrevalidacionPV, NumPag, CantRegxPag);
        }
    }
}
