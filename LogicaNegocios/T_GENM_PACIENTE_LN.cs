using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PACIENTE_LN
    {
        public Dictionary<string, object> prd_inserta_paciente(T_GENM_PACIENTE o_T_GENM_PACIENTE)
        {
            return new T_GENM_PACIENTE_DA().prd_inserta_paciente(o_T_GENM_PACIENTE);
        }
        public List<T_GENM_PACIENTE> prd_sel_pag_paciente(string txtTipoDocumento, string txtNumeroDoc, string txtApellidos, string txtNombres, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PACIENTE_DA().prd_sel_pag_paciente(txtTipoDocumento, txtNumeroDoc, txtApellidos, txtNombres, NumPag, CantRegxPag);
        }
        public T_GENM_PACIENTE prd_select_detalle_paciente(string XIDPACIENTE)
        {
            return new T_GENM_PACIENTE_DA().prd_select_detalle_paciente(XIDPACIENTE);
        }
    }
}
