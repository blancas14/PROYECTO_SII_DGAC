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
    public class T_MAE_CATEGORIA_ADRED_DA : BaseConexion
    {
        public List<T_MAE_CATEGORIA_ADRED> prd_listar_categoria_adrep()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_listar_categoria_adrep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_ADRED> l_Categoria_Adred = new List<T_MAE_CATEGORIA_ADRED>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_ADRED o_Categoria_Adred = new T_MAE_CATEGORIA_ADRED();
                        o_Categoria_Adred.ID_CATEGORIA_ADRED = Convert.ToInt32(dr["ID_CATEGORIA_ADRED"]);
                        o_Categoria_Adred.XID_CATEGORIA_ADRED = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_ADRED"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Categoria_Adred.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Categoria_Adred.Add(o_Categoria_Adred);
                    }

                    cn.Close();
                    return l_Categoria_Adred;
                }
            }
        }
    }
}
