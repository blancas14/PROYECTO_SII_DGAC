using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_GENM_PV_EMISION_PERMIS_VUELO_LN
    {
        public Dictionary<string, object> Prd_Insert_Emision_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Insert_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
        }
        public Dictionary<string, object> Prd_Insert_Actualizacion_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Insert_Actualizacion_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
        }
        public T_GENM_PV_EMISION_PERMIS_VUELO Prd_Get_Obtener_PVI(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Obtener_Emision_PVI(o_GENM_EMISION_PERMIS_VUELO_PV);
        }
        public Dictionary<string, object> Prd_Remove_Emision_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Remove_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
        }
        public Dictionary<string, object> Prd_Remove_Solicitud_Y_Permiso_Admin_PV(string ID_PV_SOLICITUD_PERMISO)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Remove_Solicitud_Y_Permiso_Admin_PV(ID_PV_SOLICITUD_PERMISO);
        }
        public Dictionary<string, object> Prd_Remove_Solo_Emision_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Remove_Solo_Emision_PV(o_GENM_EMISION_PERMIS_VUELO_PV);
        }
        public T_GENM_PV_EMISION_PERMIS_VUELO Prd_Get_Datos(int Id_Pv_Emision_Permis_Vuelo)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Get_Datos(Id_Pv_Emision_Permis_Vuelo);
        }
        public Dictionary<string, object> Prd_Insertar_Emision_Permiso_Admin(T_GENM_PV_EMISION_PERMIS_VUELO oPvEmisionPermisoVuelo)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Insertar_Emision_Permiso_Admin(oPvEmisionPermisoVuelo);
        }
        public List<T_GENM_PV_EMISION_PERMIS_VUELO> Prd_Pag_Emision_Permiso_Admin(string In_Correlativo = "", string In_Operador_Nombre_Razon = "", int page = 1, int pageSize = 10)
        {
            return new T_GENM_PV_EMISION_PERMIS_VUELO_DA().Prd_Pag_Emision_Permiso_Admin(In_Correlativo, In_Operador_Nombre_Razon, page, pageSize);
        }
    }
}
