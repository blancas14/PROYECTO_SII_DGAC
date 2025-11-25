using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_PV_PREVALIDAR_TRIPU_LN
    {
        public List<T_GENM_PV_PREVALIDAR_TRIPU> Prd_Sel_Pag_Prevalidacion_Tripulacion_Pv(string nombre, string apellidoPaterno, string apellidoMaterno, string xidPersonaJuridica, string xidUsuario, bool flgPerfilPrevalidacionAdmin, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Sel_Pag_Prevalidacion_Tripulacion_Pv(nombre, apellidoPaterno, apellidoMaterno, xidPersonaJuridica, xidUsuario, flgPerfilPrevalidacionAdmin, NumPag, CantRegxPag);
        }
        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Det_Prevalidacion_Tripulacion_Pv(T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Det_Prevalidacion_Tripulacion_Pv(o_GENM_PV_PREVALIDAR_TRIPU); 
        }
        public Dictionary<string, object> Prd_Insert_Prevalidacion_Tripulacion_Pv(T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Insert_Prevalidacion_Tripulacion_Pv(o_GENM_PV_PREVALIDAR_TRIPU);
        }
        public Dictionary<string, object> Prd_Update_Prevalidacion_Tripulacion_Pv(T_GENM_PV_PREVALIDAR_TRIPU o_GENM_PV_PREVALIDAR_TRIPU)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Update_Prevalidacion_Tripulacion_Pv(o_GENM_PV_PREVALIDAR_TRIPU);
        }
        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Obtener_Info_Tripulante_A_Prevalidar(string idTipoLicencia, string numeroLicencia)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Obtener_Info_Tripulante_A_Prevalidar(idTipoLicencia, numeroLicencia);
        }
        public List<T_GENM_PV_PREVALIDAR_TRIPU> Prd_Obtener_Info_Lista_Tripulante(string idTipoLicencia, string Usuario_SIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Obtener_Info_Lista_Tripulante(idTipoLicencia, Usuario_SIIDGAC, Fecha_Permiso_Inicio, Fecha_Permiso_Fin);
        }
        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(string idPaisEmision, string idTipoLicencia, string numeroLicencia, string UsuarioSIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(idPaisEmision, idTipoLicencia, numeroLicencia, UsuarioSIIDGAC, Fecha_Permiso_Inicio, Fecha_Permiso_Fin);
        }
        public T_GENM_PV_PREVALIDAR_TRIPU Prd_Obtener_Info_Tripulante_Por_Nombre(string nombre, string apellidoPaterno, string apellidoMaterno, string UsuarioSIIDGAC, string Fecha_Permiso_Inicio, string Fecha_Permiso_Fin)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Obtener_Info_Tripulante_Por_Nombre(nombre, apellidoPaterno, apellidoMaterno, UsuarioSIIDGAC, Fecha_Permiso_Inicio, Fecha_Permiso_Fin);
        }
        public List<T_GENM_PV_PREVALIDAR_TRIPU> Prd_Trazabilidad_Tripulante_Pv(BEPrevalidacionPV o_BEPrevalidacionPV, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Trazabilidad_Tripulante_Pv(o_BEPrevalidacionPV, NumPag, CantRegxPag);
        }
        public T_GEND_PV_TRIPULANTE Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(string idPaisEmision, string idTipoLicencia, string numeroLicencia)
        {
            return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(idPaisEmision, idTipoLicencia, numeroLicencia);
        }
        //A IMPLEMENTAR EN ACTUALIZACION
        //public T_GEND_PV_TRIPULANTE Prd_Obtener_Info_Tripulante_Por_Nombre(string nombre, string apellidoPaterno, string apellidoMaterno)
        //{
        //    return new T_GENM_PV_PREVALIDAR_TRIPU_DA().Prd_Obtener_Info_Tripulante_Por_Numero_Licencia(nombre, apellidoPaterno, apellidoMaterno);
        //}
    }
}
