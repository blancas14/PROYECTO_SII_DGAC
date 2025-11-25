using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TIPO_ASIGNACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite listar el tipo de asignación*/
        public List<T_MAE_TIPO_ASIGNACION> prd_select_tipo_asignacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_tipo_asignacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipoasignacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ASIGNACION> l_MAE_TIPO_ASIGNACION = new List<T_MAE_TIPO_ASIGNACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ASIGNACION o_TMAE_TIPO_ASIGNACION = new T_MAE_TIPO_ASIGNACION();
                        o_TMAE_TIPO_ASIGNACION.XTIPOASIGNACION = CShrapEncryption.EncryptString(dr["ID_TIPO_ASIGNACION"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TMAE_TIPO_ASIGNACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_ASIGNACION.Add(o_TMAE_TIPO_ASIGNACION);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ASIGNACION;
                }
            }
        }


    }
}
