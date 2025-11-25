using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_FIRMA_RESPONSABLE_DGAC_LN
    {
        public T_GENM_FIRMA_RESPONSABLE_DGAC Prd_Detalle_Firma_Responsable_DGAC(string XID_UNIDAD_ORGANICA)
        {
            return new T_GENM_FIRMA_RESPONSABLE_DGAC_DA().Prd_Detalle_Firma_Responsable_DGAC(XID_UNIDAD_ORGANICA);
        }
        public Dictionary<string, object> Prd_Insertar_Firma_Responsable_DGAC(T_GENM_FIRMA_RESPONSABLE_DGAC o_GENM_FIRMA_RESPONSABLE_DGAC)
        {
            return new T_GENM_FIRMA_RESPONSABLE_DGAC_DA().Prd_Insertar_Firma_Responsable_DGAC(o_GENM_FIRMA_RESPONSABLE_DGAC);
        }   
    }
}
