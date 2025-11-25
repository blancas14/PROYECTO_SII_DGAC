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
    public class T_GENM_REPOSITORIO_FILE_DA : BaseConexion
    {
        public T_GENM_REPOSITORIO_FILE prd_get_files(T_GENM_REPOSITORIO_FILE o_Repositorio)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_FILE.prd_get_files", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Repositorio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Repositorio.ID_REPOSITORIO_ORIGEN);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_REPOSITORIO_FILE> l_Repositorio = new List<T_GENM_REPOSITORIO_FILE>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPOSITORIO_FILE o_Repo = new T_GENM_REPOSITORIO_FILE();
                        o_Repo.ID_REPOSITORIO_FILE = DataUtil.ObjectToIntTryParse(dr["ID_REPOSITORIO_FILE"]);
                        o_Repo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Repo.ID_REPOSITORIO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_REPOSITORIO_ORIGEN"]);
                        o_Repo.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        l_Repositorio.Add(o_Repo);
                    }
                    o_Repositorio.l_T_GENM_REPOSITORIO_FILE = l_Repositorio;

                    cn.Close();

                    return o_Repositorio;
                }
            }
        }
        public List<T_GENM_REPOSITORIO_FILE> prd_listar_carpetas()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_FILE.prd_listar_carpetas", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPOSITORIO_FILE> l_Genm_Archivo = new List<T_GENM_REPOSITORIO_FILE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPOSITORIO_FILE o_Carpeta = new T_GENM_REPOSITORIO_FILE();
                        o_Carpeta.ID_REPOSITORIO_FILE = Convert.ToInt32(dr["ID_REPOSITORIO_FILE"]);
                        o_Carpeta.ID_REPOSITORIO_ORIGEN = Convert.ToInt32(dr["ID_REPOSITORIO_ORIGEN"]);
                        o_Carpeta.XID_REPOSITORIO_FILE = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_REPOSITORIO_FILE"]), VariablesWeb.AuthKey);
                        o_Carpeta.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_Carpeta.ORDEN = DataUtil.ObjectToIntTryParse(dr["ORDEN"]);
                        l_Genm_Archivo.Add(o_Carpeta);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }


    }
}
