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
    public class T_GEND_BANDEJA_RAI_LN
    {
        public List<T_GEND_BANDEJA_RAI> prd_select_bandeja_rai(string Index, string Ident)
        {
            return new T_GEND_BANDEJA_RAI_DA().prd_select_bandeja_rai(Index, Ident);
        }
        public Dictionary<string, object> prd_registrar_mensaje_rai(T_GEND_BANDEJA_RAI o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            return new T_GEND_BANDEJA_RAI_DA().prd_registrar_mensaje_rai(o_T_Genm_Bandeja, xEleArchivo);
        }
        public string prd_valida_envio(int Id_Identificador)
        {
            return new T_GEND_BANDEJA_RAI_DA().prd_valida_envio(Id_Identificador);
        }
        public Dictionary<string, object> prd_registrar_message_rai(T_GEND_BANDEJA_RAI o_T_Genm_Bandeja, XElement xEleArchivo)
        {
            return new T_GEND_BANDEJA_RAI_DA().prd_registrar_message_rai(o_T_Genm_Bandeja, xEleArchivo);
        }
    }
}
