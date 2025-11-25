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
    public class T_MAE_EVENTO_SUCESO_DA : BaseConexion
    {
        public List<T_MAE_EVENTO_SUCESO> prd_listar_evento_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_SNSP.prd_listar_evento_suceso", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_EVENTO_SUCESO> l_Evento_Suceso = new List<T_MAE_EVENTO_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_EVENTO_SUCESO o__Evento_Suceso = new T_MAE_EVENTO_SUCESO();
                        o__Evento_Suceso.ID_EVENTO_SUCESO = Convert.ToInt32(dr["ID_EVENTO_SUCESO"]);
                        o__Evento_Suceso.XID_EVENTO_SUCESO = CShrapEncryption.EncryptString(dr["ID_EVENTO_SUCESO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o__Evento_Suceso.CODIGO = dr["CODIGO"].ToString();
                        l_Evento_Suceso.Add(o__Evento_Suceso);
                    }

                    cn.Close();
                    return l_Evento_Suceso;
                }
            }
        }
    }

}
