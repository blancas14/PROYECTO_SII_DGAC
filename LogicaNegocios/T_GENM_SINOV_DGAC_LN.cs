using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_SINOV_DGAC_LN
    {
        public List<T_GENM_SINOV_DGAC> prd_pag_suceso_sinov(string str_fec_ini, string str_fec_fin, int Id_CT, int page = 1, int pageSize = 10)
        {
            return new T_GENM_SINOV_DGAC_DA().prd_pag_suceso_sinov(str_fec_ini, str_fec_fin, Id_CT, page, pageSize);
        }
        public List<T_GENM_SINOV_DGAC> prd_rpt_sinov(string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_SINOV_DGAC_DA().prd_rpt_sinov(str_fec_ini, str_fec_fin);
        }
        public List<T_MAE_TAXONOMIA_SUCESO> prd_get_taxonomia_sinov()
        {
            return new T_GENM_SINOV_DGAC_DA().prd_get_taxonomia_sinov();
        }
        public List<T_GENM_SINOV_DGAC> prd_pag_envios_sinov(string str_fec_ini, string str_fec_fin, int Id_CT, int page = 1, int pageSize = 10)
        {
            return new T_GENM_SINOV_DGAC_DA().prd_pag_envios_sinov(str_fec_ini, str_fec_fin, Id_CT, page, pageSize);
        }
        public List<T_GENM_SINOV_DGAC> prd_pag_suceso_admin_sinov(string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_SINOV_DGAC_DA().prd_pag_suceso_admin_sinov(str_fec_ini, str_fec_fin, page, pageSize);
        }
        public T_GENM_SINOV_DGAC prd_get_sinov(int Id_Sinov)
        {
            return new T_GENM_SINOV_DGAC_DA().prd_get_sinov(Id_Sinov);
        }
    }
}
