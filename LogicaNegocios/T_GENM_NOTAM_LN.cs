using Entidades.Helpers;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos;

namespace LogicaNegocios
{
    public class T_GENM_NOTAM_LN
    {
        public List<T_GENM_NOTAM> prd_pag_notam(int Id_Aerodromo, int Id_Ano, int Id_Numero, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_NOTAM_DA().prd_pag_notam(Id_Aerodromo, Id_Ano, Id_Numero, str_fec_ini, str_fec_fin, NumPag, CantRegxPag);
        }
        public T_GENM_NOTAM prd_get_notam(string Id_Notam)
        {
            return new T_GENM_NOTAM_DA().prd_get_notam(Id_Notam);
        }
        public Dictionary<string, object> prd_insertar_notam(T_GENM_NOTAM o_Notam)
        {
            return new T_GENM_NOTAM_DA().prd_insertar_notam(o_Notam);
        }
        public Dictionary<string, object> prd_update_notam(T_GENM_NOTAM o_Notam)
        {
            return new T_GENM_NOTAM_DA().prd_update_notam(o_Notam);
        }
        public List<T_GENM_NOTAM> prd_rpt_notam(int Id_Aerodromo = 0, int Id_Ano = 0, int Id_Numero = 0, string str_fec_ini = "", string str_fec_fin = "")
        {
            return new T_GENM_NOTAM_DA().prd_rpt_notam(Id_Aerodromo, Id_Ano, Id_Numero, str_fec_ini, str_fec_fin);
        }
        public List<T_GENM_MONITOREO_NOTAM> prd_get_monitoreo_notam(string Id_Notam)
        {
            return new T_GENM_NOTAM_DA().prd_get_monitoreo_notam(Id_Notam);
        }
        public List<T_GENM_NOTAM> prd_get_nro_notam(int Id_Ano)
        {
            return new T_GENM_NOTAM_DA().prd_get_nro_notam(Id_Ano);
        }
    }
}
