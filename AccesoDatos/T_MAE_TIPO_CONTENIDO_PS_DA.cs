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
    public class T_MAE_TIPO_CONTENIDO_PS_DA : BaseConexion
    {
        public List<T_MAE_TIPO_CONTENIDO_PS> prd_lista_tipo_contenido()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_lista_tipo_contenido", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CONTENIDO_PS> l_t_Mae_Contenido = new List<T_MAE_TIPO_CONTENIDO_PS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CONTENIDO_PS o_MAE_TIPO_CONTENIDO = new T_MAE_TIPO_CONTENIDO_PS();
                        o_MAE_TIPO_CONTENIDO.ID_TIPO_CONTENIDO_PS = Convert.ToInt32(dr["ID_TIPO_CONTENIDO_PS"].ToString().Trim());
                        o_MAE_TIPO_CONTENIDO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_MAE_TIPO_CONTENIDO.XID_TIPO_CONTENIDO_PS = CShrapEncryption.EncryptString(dr["ID_TIPO_CONTENIDO_PS"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        l_t_Mae_Contenido.Add(o_MAE_TIPO_CONTENIDO);
                    }

                    cn.Close();
                    return l_t_Mae_Contenido;

                }
            }
        }
    }
}
