using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_FIRMA_LIC_LN
    {
        public T_GENM_FIRMA_LIC prd_det_firma_lic(int Id_Firma_Lic)
        {
            return new T_GENM_FIRMA_LIC_DA().prd_det_firma_lic(Id_Firma_Lic);
        }
        public List<T_GENM_FIRMA_LIC> prd_select_firma_lic()
        {
            return new T_GENM_FIRMA_LIC_DA().prd_select_firma_lic();
        }
        public Dictionary<string, object> prd_inserta_firma_lic(T_GENM_FIRMA_LIC o_TMAE_FIRMA_LIC)
        {
            return new T_GENM_FIRMA_LIC_DA().prd_inserta_firma_lic(o_TMAE_FIRMA_LIC);
        }
        public Dictionary<string, object> prd_actualiza_firma_lic(T_GENM_FIRMA_LIC o_TMAE_FIRMA_LIC)
        {
            return new T_GENM_FIRMA_LIC_DA().prd_actualiza_firma_lic(o_TMAE_FIRMA_LIC);
        }
        public List<T_GENM_PERSONA_NATURAL> prd_select_persona_natural()
        {
            return new T_GENM_FIRMA_LIC_DA().prd_select_persona_natural();
        }
    }
}
