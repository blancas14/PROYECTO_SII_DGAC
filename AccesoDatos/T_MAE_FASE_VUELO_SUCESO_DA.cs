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
    public class T_MAE_FASE_VUELO_SUCESO_DA : BaseConexion
    {
        public List<T_MAE_FASE_VUELO_SUCESO> prd_select_fase_vuelo_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_FASE_VUELO_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_FASE_VUELO_SUCESO> lMaeFaseVueloSuceso = new List<T_MAE_FASE_VUELO_SUCESO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_FASE_VUELO_SUCESO oMaeFaseVueloSuceso = new T_MAE_FASE_VUELO_SUCESO();
                        oMaeFaseVueloSuceso.XID_FASE_VUELO_SUCESO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_FASE_VUELO_SUCESO"]), VariablesWeb.AuthKey);
                        oMaeFaseVueloSuceso.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeFaseVueloSuceso.Add(oMaeFaseVueloSuceso);
                    }

                    cn.Close();

                    return lMaeFaseVueloSuceso;
                }
            }
        }
    }
}
