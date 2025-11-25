using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_CARGO_OPERADOR_DA : BaseConexion
    {
        public List<T_MAE_CARGO_OPERADOR> prd_select_cargo_operador()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_CARGO_OPERADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Cargo_Operador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARGO_OPERADOR> lMaeCargoOperador = new List<T_MAE_CARGO_OPERADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARGO_OPERADOR oMaeCargoOperador = new T_MAE_CARGO_OPERADOR();
                        oMaeCargoOperador.XID_CARGO_OPERADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CARGO_OPERADOR"]), VariablesWeb.AuthKey);
                        oMaeCargoOperador.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeCargoOperador.Add(oMaeCargoOperador);
                    }

                    cn.Close();

                    return lMaeCargoOperador;
                }
            }
        }
    }
}
