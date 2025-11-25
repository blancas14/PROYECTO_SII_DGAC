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
    public class T_GEND_ARCHIVO_OBS_CIAA_DA : BaseConexion
    {
        public T_GEND_ARCHIVO_OBS_CIAA prd_get_archivo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_get_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Index);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_OBS_CIAA o_GENM_FILE = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_FILE = new T_GEND_ARCHIVO_OBS_CIAA();
                        o_GENM_FILE.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GENM_FILE.ARCHIVO = DataUtil.NullString(dr["ARCHIVO"]);
                    }

                    cn.Close();

                    return o_GENM_FILE;
                }
            }
        }
    }
}
