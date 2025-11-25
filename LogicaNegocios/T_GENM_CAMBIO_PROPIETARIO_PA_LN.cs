using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CAMBIO_PROPIETARIO_PA_LN
    {
        public List<T_GENM_CAMBIO_PROPIETARIO_PA> prd_sel_pag_cambio_propietario(string txtContRegistro, string txtProPropietarioAnt, string txtProPropietarioAct, string txtProMotivo, string txtFechaDesde, string txtFechaHasta, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_CAMBIO_PROPIETARIO_PA_DA().prd_sel_pag_cambio_propietario(txtContRegistro, txtProPropietarioAnt, txtProPropietarioAct, txtProMotivo, txtFechaDesde, txtFechaHasta, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_cambio_propietario(T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA)
        {
            return new T_GENM_CAMBIO_PROPIETARIO_PA_DA().prd_inserta_cambio_propietario(o_TGENM_CAMBIOPROPIETARIOPA);
        }
        public Dictionary<string, object> prd_actua_camb_propietario_pa(T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA)
        {
            return new T_GENM_CAMBIO_PROPIETARIO_PA_DA().prd_actua_camb_propietario_pa(o_TGENM_CAMBIOPROPIETARIOPA);
        }
        public T_GENM_CAMBIO_PROPIETARIO_PA prd_detalle_cambio_propietario(T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA)
        {
            return new T_GENM_CAMBIO_PROPIETARIO_PA_DA().prd_detalle_cambio_propietario(o_TGENM_CAMBIOPROPIETARIOPA);
        }
        public T_GENM_CAMBIO_PROPIETARIO_PA prd_last_cambio_propietario(string CONTREGISTRO)
        {
            return new T_GENM_CAMBIO_PROPIETARIO_PA_DA().prd_last_cambio_propietario(CONTREGISTRO);
        }
    }
}
