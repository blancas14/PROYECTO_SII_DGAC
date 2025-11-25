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
    public class T_GEND_CORREO_PROCESO_DGAC_DA : BaseConexion
    {
        public List<T_GEND_CORREO_PROCESO_DGAC> prd_select_correo_cc(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_select_correo_cc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CORREO_PROCESO_DGAC> l_Correo = new List<T_GEND_CORREO_PROCESO_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CORREO_PROCESO_DGAC o_Correo = new T_GEND_CORREO_PROCESO_DGAC();
                        o_Correo.XID_CORREO_PROCESO_DGAC = CShrapEncryption.EncryptString(dr["ID_CORREO_PROCESO_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        l_Correo.Add(o_Correo);
                    }

                    cn.Close();
                    return l_Correo;
                }
            }
        }

        public T_GEND_CORREO_PROCESO_DGAC prd_det_correo_proceso(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_det_correo_proceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Proceso", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_CORREO_PROCESO_DGAC obj_TMAE_PROCESO_DGAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_PROCESO_DGAC = new T_GEND_CORREO_PROCESO_DGAC();
                        obj_TMAE_PROCESO_DGAC.XID_PROCESO_DGAC = CShrapEncryption.EncryptString(dr["ID_PROCESO_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_PROCESO_DGAC.DESTINATARIO = dr["CORREO"].ToString().Trim();
                        obj_TMAE_PROCESO_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_PROCESO_DGAC;

                }
            }
        }
    }
}
