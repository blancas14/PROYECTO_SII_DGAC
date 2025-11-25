using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_OFICIO_INSPECCION_PS_LN
    {
        public T_GENM_OFICIO_INSPECCION_PS prd_det_oficio_ps(T_GENM_OFICIO_INSPECCION_PS o_Oficio_PS)
        {
            return new T_GENM_OFICIO_INSPECCION_PS_DA().prd_det_oficio_ps(o_Oficio_PS);
        }
        public Dictionary<string, object> prd_inserta_oficio_ps(T_GENM_OFICIO_INSPECCION_PS o_Oficio_PS)
        {
            return new T_GENM_OFICIO_INSPECCION_PS_DA().prd_inserta_oficio_ps(o_Oficio_PS);
        }
        public Dictionary<string, object> prd_update_oficio_ps(T_GENM_OFICIO_INSPECCION_PS o_Oficio_PS)
        {
            return new T_GENM_OFICIO_INSPECCION_PS_DA().prd_update_oficio_ps(o_Oficio_PS);
        }
        public List<T_GENM_OFICIO_INSPECCION_PS> prd_det_oficio_insp_ps(string Id_Inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_PS_DA().prd_det_oficio_insp_ps(Id_Inspeccion);
        }
        public T_GENM_OFICIO_INSPECCION_PS prd_rpt_oficio_ps(string Id_Oficio_PS)
        {
            return new T_GENM_OFICIO_INSPECCION_PS_DA().prd_rpt_oficio_ps(Id_Oficio_PS);
        }
        public List<T_GENM_OFICIO_INSPECCION_PS> prd_get_contacto_oficio(string Id_Oficio_PS)
        {
            return new T_GENM_OFICIO_INSPECCION_PS_DA().prd_get_contacto_oficio(Id_Oficio_PS);
        }
        public List<T_GENM_OFICIO_INSPECCION_PS> prd_sel_oficio_ps(int Id_Persona_Juridica, int Id_Anio)
        {
            return new T_GENM_OFICIO_INSPECCION_PS_DA().prd_sel_oficio_ps(Id_Persona_Juridica, Id_Anio);
        }
    }
}
