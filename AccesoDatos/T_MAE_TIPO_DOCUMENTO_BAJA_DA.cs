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
    public class T_MAE_TIPO_DOCUMENTO_BAJA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_TIPO_DOCUMENTO_BAJA> prd_sel_tipo_doc_baja()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_tipo_doc_baja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Documento_Baja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOCUMENTO_BAJA> l_MAE_TIPO_DOCUMENTO_BAJA = new List<T_MAE_TIPO_DOCUMENTO_BAJA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO_BAJA o_TIPO_DOCUMENTO_BAJA = new T_MAE_TIPO_DOCUMENTO_BAJA();
                        o_TIPO_DOCUMENTO_BAJA.ID_TIPO_DOCUMENTO_BAJA = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO_BAJA"].ToString().Trim());
                        o_TIPO_DOCUMENTO_BAJA.XID_TIPO_DOCUMENTO_BAJA = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO_BAJA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TIPO_DOCUMENTO_BAJA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_DOCUMENTO_BAJA.Add(o_TIPO_DOCUMENTO_BAJA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOCUMENTO_BAJA;
                }
            }
        }


    }
}
