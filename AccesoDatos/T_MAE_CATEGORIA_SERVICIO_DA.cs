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
    public class T_MAE_CATEGORIA_SERVICIO_DA : BaseConexion
    {
        public List<T_MAE_CATEGORIA_SERVICIO> PRD_PAGINA_CATEGORIA_SERVICO(string DESCRIPCION, int IntPag, int CantPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PANEL_SERVICIO.prd_sel_pag_cat_servicio", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Categoria", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = IntPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_SERVICIO> l_MAE_CATEGORIA_SERVICIO = new List<T_MAE_CATEGORIA_SERVICIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_SERVICIO o_T_MAE_CATEGORIA_SERVICIO = new T_MAE_CATEGORIA_SERVICIO();
                        o_T_MAE_CATEGORIA_SERVICIO.XID_CATEGORIA_SERVICIO = CShrapEncryption.EncryptString(dr["ID_CATEGORIA_SERVICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_CATEGORIA_SERVICIO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_CATEGORIA_SERVICIO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_CATEGORIA_SERVICIO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_CATEGORIA_SERVICIO.Add(o_T_MAE_CATEGORIA_SERVICIO);
                    }

                    cn.Close();
                    return l_MAE_CATEGORIA_SERVICIO;
                }
            }
        }
    }
}
