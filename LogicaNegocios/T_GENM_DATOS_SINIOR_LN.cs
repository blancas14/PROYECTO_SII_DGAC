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
    public class T_GENM_DATOS_SINIOR_LN
    {
        public List<T_GENM_DATOS_SINIOR> sp_prd_pag_suceso_sinov(string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_DATOS_SINIOR_DA().sp_prd_pag_suceso_sinov(str_fec_ini, str_fec_fin, page, pageSize);
        }
        public T_GENM_DATOS_SINIOR sp_prd_get_sinov(int Id_Codigo)
        {
            return new T_GENM_DATOS_SINIOR_DA().sp_prd_get_sinov(Id_Codigo);
        }
        public T_GENM_DATOS_SINIOR sp_prd_numero_sinov(string Id_Numero)
        {
            return new T_GENM_DATOS_SINIOR_DA().sp_prd_numero_sinov(Id_Numero);
        }
        public List<T_GENM_DATOS_SINIOR> sp_prd_rpt_sinov(string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_DATOS_SINIOR_DA().sp_prd_rpt_sinov(str_fec_ini, str_fec_fin);
        }
    }
}
