using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_BANDEJA_CIAA_LN
    {
        public T_GENM_SUCESO_AEREO prd_get_suceso_aereo(string Index)
        {
            return new T_GENM_BANDEJA_CIAA_DA().prd_get_suceso_aereo(Index);
        }
        public List<T_GENM_SUCESO_AEREO> prd_pag_suceso_aereo(int Id_Persona_Juridica, string CODIGO_CIAA, int NumPag, int CantRegxPag)
        {
            return new T_GENM_BANDEJA_CIAA_DA().prd_pag_suceso_aereo(
               Id_Persona_Juridica,
               CODIGO_CIAA,
               NumPag,
               CantRegxPag);
        }
    }
}
