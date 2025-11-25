using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CAMBIO_MATRICULA_PA_LN
    {
        public Dictionary<string, object> prd_inserta_cambio_matricula(T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA)
        {
            return new T_GENM_CAMBIO_MATRICULA_PA_DA().prd_inserta_cambio_matricula(o_TGENM_CAMBIOMATRICULAPA);
        }
        public T_GENM_CAMBIO_MATRICULA_PA prd_detalle_cambio_matricula(T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA)
        {
            return new T_GENM_CAMBIO_MATRICULA_PA_DA().prd_detalle_cambio_matricula(o_TGENM_CAMBIOMATRICULAPA);
        }
        public List<T_GENM_CAMBIO_MATRICULA_PA> prd_sel_pag_cambio_matricula(string txtContRegistro, string txtMatriculaAnt, string txtMatriculaAct, string txtProMotivo, string txtProMotivoMatricula, string txtFechaDesde, string txtFechaHasta, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_CAMBIO_MATRICULA_PA_DA().prd_sel_pag_cambio_matricula(txtContRegistro, txtMatriculaAnt, txtMatriculaAct, txtProMotivo, txtProMotivoMatricula, txtFechaDesde, txtFechaHasta, NumPag, CantRegxPag);
        }
    }
}
