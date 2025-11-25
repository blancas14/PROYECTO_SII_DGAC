using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LogicaNegocios

{
    public class T_GENM_CONTACTO_PNATURAL_LN
    {
        public Dictionary<string, object> prd_Inserta_Contacto_CNatural(T_GENM_CONTACTO_PNATURAL oContactoPNatural)
        {
            return new T_GENM_CONTACTO_PNATURAL_DA().prd_Inserta_Contacto_CNatural(oContactoPNatural);
        }

        //INSERTA CONTACTO CERTIFICACIONES WWSS
        public Dictionary<string, object> prd_Inserta_Contacto_PN_WWSS(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA)
        {
            return new T_GENM_CONTACTO_PNATURAL_DA().prd_Inserta_Contacto_CNatural_WWSS(oContactoPNatural, XPERSONAJURIDICA);
        }

        //INSERTA CONTACTO WWSS
        public Dictionary<string, object> prd_add_contacto_auto(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA, string XAUTORIZACION)
        {
            return new T_GENM_CONTACTO_PNATURAL_DA().prd_add_contacto_auto(oContactoPNatural, XPERSONAJURIDICA, XAUTORIZACION);
        }
        public T_GENM_CONTACTO_PNATURAL prd_det_contacto_auto(string In_Contacto_Auto)
        {
            return new T_GENM_CONTACTO_PNATURAL_DA().prd_det_contacto_auto(In_Contacto_Auto);        
        }

        public Dictionary<string, object> prd_add_contacto(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA)
        {
            return new T_GENM_CONTACTO_PNATURAL_DA().prd_add_contacto(oContactoPNatural, XPERSONAJURIDICA);
        }

        public T_GENM_CONTACTO_PNATURAL prd_det_contacto(string In_Contacto)
        {
            return new T_GENM_CONTACTO_PNATURAL_DA().prd_det_contacto(In_Contacto);
        }
        public Dictionary<string, object> prd_add_contacto_pa(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA)
        {
            return new T_GENM_CONTACTO_PNATURAL_DA().prd_add_contacto_pa(oContactoPNatural, XPERSONAJURIDICA);
        }
    }
}
