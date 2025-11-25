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
    public class T_GENM_DASHBOARD_SSP_LN
    {
        public BEDashboardSSP prd_rpt_filtro_aga()
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_filtro_aga();
        }
        public BEDashboardSSP prd_rpt_tipo_suceso_aga(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_tipo_suceso_aga(objData);
        }        
        public BEDashboardSSP prd_rpt_sub_tipo_suceso_aga(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_sub_tipo_suceso_aga(objData);
        }
        public BEDashboardSSP prd_rpt_anio_tipo_suceso_aga(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_anio_tipo_suceso_aga(objData);
        }

        public BEDashboardSSP prd_rpt_totales_suceso_aga(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_totales_suceso_aga(objData);
        }

        public BEDashboardSSP prd_rpt_general_aga(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_general_aga(objData);
        }
        public BEDashboardSSP prd_rpt_filtro_ibis()
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_filtro_ibis();
        }
        public BEDashboardSSP prd_rpt_general_ibis(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_general_ibis(objData);
        }
        public BEDashboardSSP prd_rpt_filtro_ops()
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_filtro_ops();
        }

        public BEDashboardSSP prd_rpt_filtro_ids(int Id_Giro)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_filtro_ids(Id_Giro);
        }
        public BEDashboardSSP prd_rpt_general_ops(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_general_ops(objData);
        }
        public BEDashboardSSP prd_rpt_general_ids(BEDashboardSSP objData)
        {
            return new T_GENM_DASHBOARD_SSP_DA().prd_rpt_general_ids(objData);
        }
    }
}
