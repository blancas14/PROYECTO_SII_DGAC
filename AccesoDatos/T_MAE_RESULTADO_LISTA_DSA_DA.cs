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
    public class T_MAE_RESULTADO_LISTA_DSA_DA : BaseConexion
    {
        public List<T_MAE_RESULTADO_LISTA_DSA> prd_lista_resultado_dsa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_resultado_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_RESULTADO_LISTA_DSA> l_T_MAE_RESULTADO_LISTA_DSA = new List<T_MAE_RESULTADO_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_RESULTADO_LISTA_DSA o_TMAE_RESULTADO_LISTA_DSA = new T_MAE_RESULTADO_LISTA_DSA();
                        o_TMAE_RESULTADO_LISTA_DSA.XID_RESULTADO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_RESULTADO_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_RESULTADO_LISTA_DSA.ID_RESULTADO_LISTA_DSA = Convert.ToInt32(dr["ID_RESULTADO_LISTA_DSA"].ToString());
                        o_TMAE_RESULTADO_LISTA_DSA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_RESULTADO_LISTA_DSA.ABREVIATURA = dr["ABREVIATURA"].ToString().Trim();
                        l_T_MAE_RESULTADO_LISTA_DSA.Add(o_TMAE_RESULTADO_LISTA_DSA);
                    }

                    cn.Close();
                    return l_T_MAE_RESULTADO_LISTA_DSA;

                }
            }

        }
    }
}
