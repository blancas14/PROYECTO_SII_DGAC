using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_CARGO_IDE_DA : BaseConexion
    {
        public List<T_MAE_CARGO_IDE> prd_select_cargo_ide()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_select_cargo_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARGO_IDE> l_GENM_CARGO = new List<T_MAE_CARGO_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARGO_IDE o_TGENM_CARGO = new T_MAE_CARGO_IDE();
                        o_TGENM_CARGO.ID_CARGO_IDE = Convert.ToInt32(dr["ID_CARGO_IDE"]);
                        o_TGENM_CARGO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_CARGO.XID_CARGO_IDE = CShrapEncryption.EncryptString(dr["ID_CARGO_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GENM_CARGO.Add(o_TGENM_CARGO);
                    }

                    cn.Close();
                    return l_GENM_CARGO;
                }
            }
        }
    }
}
