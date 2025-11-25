using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PASO_PERMISO_AUT_DA : BaseConexion
    {
        public List<T_GEND_PASO_PERMISO_AUT> PRD_SEL_OBS_PASO_COMPROMETEDOR(T_GENM_PASO_PERMISO_AUT o_GENM_PASO_PERMISO_AUT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SEL_OBS_PASO_COMPROMETEDOR", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PASO_PERMISO_AUT.XID_PERMISO_VUELO,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_SituaciónPV", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_PASO_PERMISO_AUT.XID_SITUACION_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_ObsPaso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PASO_PERMISO_AUT> l_T_GEND_PASO_PERMISO_AUT = new List<T_GEND_PASO_PERMISO_AUT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PASO_PERMISO_AUT o_T_GEND_PASO_PERMISO_AUT = new T_GEND_PASO_PERMISO_AUT();
                        o_T_GEND_PASO_PERMISO_AUT.ID_DPASO_PERMISO_AUT = DataUtil.ObjectToInt32(dr["ID_DPASO_PERMISO_AUT"].ToString());
                        o_T_GEND_PASO_PERMISO_AUT.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        l_T_GEND_PASO_PERMISO_AUT.Add(o_T_GEND_PASO_PERMISO_AUT);
                    }

                    cn.Close();
                    return l_T_GEND_PASO_PERMISO_AUT;
                }
            }
        }
    }
}
