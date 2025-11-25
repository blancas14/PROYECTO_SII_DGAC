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
    public class T_MAE_DEPENDENCIA_ATS_DA : BaseConexion
    {
        public List<T_MAE_DEPENDENCIA_ATS> prd_lista_dependencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_lista_dependencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_DEPENDENCIA_ATS> l_Dependencia = new List<T_MAE_DEPENDENCIA_ATS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_DEPENDENCIA_ATS o_Dependencia = new T_MAE_DEPENDENCIA_ATS();
                        o_Dependencia.ID_DEPENDENCIA_ATS = Convert.ToInt32(dr["ID_DEPENDENCIA_ATS"]);
                        o_Dependencia.XID_DEPENDENCIA_ATS = CShrapEncryption.EncryptString(dr["ID_DEPENDENCIA_ATS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Dependencia.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_Dependencia.Add(o_Dependencia);
                    }

                    cn.Close();
                    return l_Dependencia;
                }
            }
        }
    }
}
