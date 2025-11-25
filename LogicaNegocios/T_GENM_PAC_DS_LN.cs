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
    public class T_GENM_PAC_DS_LN
    {
        public T_GENM_PAC_DS prd_get_discrepancia_avsec(T_GENM_PAC_DS o_PAC)
        {
            return new T_GENM_PAC_DS_DA().prd_get_discrepancia_avsec(o_PAC);
        }
        public Dictionary<string, object> prd_insertar_pac_ds(T_GENM_PAC_DS o_Pac)
        {
            return new T_GENM_PAC_DS_DA().prd_insertar_pac_ds(o_Pac);
        }
        public T_GENM_PAC_DS prd_get_busqueda_avsec(int Id_Persona_Juridica)
        {
            return new T_GENM_PAC_DS_DA().prd_get_busqueda_avsec(Id_Persona_Juridica);
        }
        public T_GENM_PAC_DS prd_get_correo(int In_CT, int Id_Oficio_Inspeccion)
        {
            return new T_GENM_PAC_DS_DA().prd_get_correo(In_CT, Id_Oficio_Inspeccion);
        }
        public T_GENM_PAC_DS prd_get_pac_ds(string Id_Oficio_Inspeccion)
        {
            return new T_GENM_PAC_DS_DA().prd_get_pac_ds(Id_Oficio_Inspeccion);
        }
    }
}
