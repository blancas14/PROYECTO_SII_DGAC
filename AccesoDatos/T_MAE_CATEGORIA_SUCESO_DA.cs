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
    public class T_MAE_CATEGORIA_SUCESO_DA : BaseConexion
    {
        public List<T_MAE_CATEGORIA_SUCESO> prd_select_categoria_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_CATEGORIA_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Categoria_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_SUCESO> lMaeCategoriaSuceso = new List<T_MAE_CATEGORIA_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_SUCESO oMaeCategoriaSuceso = new T_MAE_CATEGORIA_SUCESO();
                        oMaeCategoriaSuceso.XID_CATEGORIA_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_SUCESO"]), VariablesWeb.AuthKey);
                        oMaeCategoriaSuceso.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                        oMaeCategoriaSuceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeCategoriaSuceso.Add(oMaeCategoriaSuceso);
                    }

                    cn.Close();

                    return lMaeCategoriaSuceso;
                }
            }
        }
    }
}
