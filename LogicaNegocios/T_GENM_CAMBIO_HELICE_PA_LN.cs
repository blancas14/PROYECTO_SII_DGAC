using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CAMBIO_HELICE_PA_LN
    {
        public List<T_GENM_CAMBIO_HELICE_PA> prd_sel_pag_cambio_helice(string txtIdHelicesPA, string ITEM, string txtHelSerieAnt, string txtHelSerieAct, string txtFechaDesde, string txtFechaHasta, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_CAMBIO_HELICE_PA_DA().prd_sel_pag_cambio_helice(txtIdHelicesPA, ITEM, txtHelSerieAnt, txtHelSerieAct, txtFechaDesde, txtFechaHasta, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_cambio_helice(T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA)
        {
            return new T_GENM_CAMBIO_HELICE_PA_DA().prd_inserta_cambio_helice(o_TGENM_CAMBIOHELICEPA);
        }
        public T_GENM_CAMBIO_HELICE_PA prd_detalle_cambio_helice(T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA)
        {
            return new T_GENM_CAMBIO_HELICE_PA_DA().prd_detalle_cambio_helice(o_TGENM_CAMBIOHELICEPA);
        }
    }
}
