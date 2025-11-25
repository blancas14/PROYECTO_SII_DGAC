using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_DET_CONTENEDOR_DSA_DA : BaseConexion
    {
        public T_GEND_DET_CONTENEDOR_DSA prd_get_det_contenido_lista(T_GEND_DET_CONTENEDOR_DSA o_TGEND_DET_CONTENEDOR_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_det_contenido_lista", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DET_CONTENEDOR_DSA.XID_CONTENIDO_LISTA_DSA.Trim(), VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("Out_Cur_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lista_Contenedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DET_CONTENEDOR_DSA o_Contenido_Lista = new T_GEND_DET_CONTENEDOR_DSA(); ;
                    o_Contenido_Lista.XID_CONTENIDO_LISTA_DSA = o_TGEND_DET_CONTENEDOR_DSA.XID_CONTENIDO_LISTA_DSA;

                    List<T_MAE_CONTENEDOR_DSA> l_Contenedor = new List<T_MAE_CONTENEDOR_DSA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CONTENEDOR_DSA o_Contenedor = new T_MAE_CONTENEDOR_DSA();
                        o_Contenedor.ID_CONTENEDOR_DSA = Convert.ToInt32(dr["ID_CONTENEDOR_DSA"]);
                        o_Contenedor.DESCRIPCION = Regex.Replace(dr["DESCRIPCION"].ToString(), @"<[^>]*>", String.Empty);
                        l_Contenedor.Add(o_Contenedor);
                    }

                    List<int> l_Contenedor_Lista = new List<int>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_CONTENEDOR_DSA o_Contenedor = new T_MAE_CONTENEDOR_DSA();
                        o_Contenedor.ID_CONTENEDOR_DSA = Convert.ToInt32(dr["ID_CONTENEDOR_DSA"]);
                        l_Contenedor_Lista.Add(o_Contenedor.ID_CONTENEDOR_DSA);
                    }

                    o_Contenido_Lista.l_T_MAE_CONTENEDOR_DSA = l_Contenedor;
                    o_Contenido_Lista.ID_CONTENEDORES_DSA = l_Contenedor_Lista;

                    cn.Close();
                    return o_Contenido_Lista;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_det_contenido(T_GEND_DET_CONTENEDOR_DSA o_TGEND_DET_CONTENEDOR_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_det_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_DET_CONTENEDOR_DSA.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Contenedor", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_DET_CONTENEDOR_DSA.XID_CONTENEDOR_DSA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_DET_CONTENEDOR_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_DET_CONTENEDOR_DSA.FEC_REG;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }

        

    }
}
