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
    public class T_MAE_ACCESO_LISTA_IDE_DA : BaseConexion
    {
        public List<T_MAE_ACCESO_LISTA_IDE> prd_get_acceso_ide()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_get_acceso_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ACCESO_LISTA_IDE> l_Acceso = new List<T_MAE_ACCESO_LISTA_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ACCESO_LISTA_IDE o_Acceso = new T_MAE_ACCESO_LISTA_IDE();
                        o_Acceso.ID_ACCESO_LISTA_IDE = DataUtil.ObjectToIntTryParse(dr["ID_ACCESO_LISTA_IDE"]);
                        o_Acceso.XID_ACCESO_LISTA_IDE = DataUtil.ObjectToStringTryParse(dr["ID_ACCESO_LISTA_IDE"]);
                        o_Acceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Acceso.Add(o_Acceso);
                    }

                    cn.Close();
                    return l_Acceso;
                }
            }
        }
    }
}
