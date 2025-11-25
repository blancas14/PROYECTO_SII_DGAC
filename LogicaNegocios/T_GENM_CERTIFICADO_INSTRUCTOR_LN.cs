using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CERTIFICADO_INSTRUCTOR_LN
    {
        public Dictionary<string, object> prd_insertar_certificado(T_GENM_CERTIFICADO_INSTRUCTOR oCertificado)
        {
            return new T_GENM_CERTIFICADO_INSTRUCTOR_DA().prd_insertar_certificado(oCertificado);
        }

        public List<T_GENM_CERTIFICADO_INSTRUCTOR> prd_pag_certificado(string In_Nombre, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_CERTIFICADO_INSTRUCTOR_DA().prd_pag_certificado(In_Nombre, str_fec_ini, str_fec_fin, NumPag, CantRegxPag);
        }
    }
}
