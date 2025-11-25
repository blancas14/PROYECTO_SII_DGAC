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
    public class T_GENM_FILE_AERODROMO_DA : BaseConexion
    {
        public List<T_GENM_FILE_AERODROMO> prd_pag_Carrusel(int PAGE, int PAGESIZE, string XID_AERODROMO, string TIPO_FILE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_ListaCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Tipo_File", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(TIPO_FILE);
                    cmd.Parameters.Add("Out_Cur_Carrusel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FILE_AERODROMO> l_GENM_FILE_AERODROMO = new List<T_GENM_FILE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO();
                        o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO = CShrapEncryption.EncryptString(dr["ID_FILE_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_FILE_AERODROMO.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_FILE_AERODROMO.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GENM_FILE_AERODROMO.NOM_ARCHIVO = DataUtil.NullString(dr["NOM_ARCHIVO"]);
                        o_GENM_FILE_AERODROMO.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"]);
                        o_GENM_FILE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                        o_GENM_FILE_AERODROMO.XFEC_REG = DataUtil.NullString(dr["FEC_REG"]);
                        l_GENM_FILE_AERODROMO.Add(o_GENM_FILE_AERODROMO);
                    }

                    cn.Close();
                    return l_GENM_FILE_AERODROMO;
                }
            }
        }

        public Dictionary<string, object> prd_Inserta_Carrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_InsertCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_FILE_AERODROMO.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_FILE_AERODROMO.DESCRIPCION);
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value =DataUtil.NullString( o_GENM_FILE_AERODROMO.NOM_ARCHIVO);
                    cmd.Parameters.Add("In_Desc_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_FILE_AERODROMO.DESC_FILE);
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FILE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FILE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_FecReg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FILE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_TipoFile", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FILE_AERODROMO.TIPO_FILE);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_modificar_Carrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_UpdateCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_File_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_FILE_AERODROMO.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_FILE_AERODROMO.DESCRIPCION);
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_FILE_AERODROMO.NOM_ARCHIVO);
                    cmd.Parameters.Add("In_Desc_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_FILE_AERODROMO.DESC_FILE);
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FILE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FILE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_FecReg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FILE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_FILE_AERODROMO prd_det_Carrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_MselectCarrusel", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Carruselservicio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Carrusel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO();
                        o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO = CShrapEncryption.EncryptString(dr["ID_FILE_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_FILE_AERODROMO.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_FILE_AERODROMO.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GENM_FILE_AERODROMO.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"]);
                        o_GENM_FILE_AERODROMO.NOM_ARCHIVO = DataUtil.NullString(dr["NOM_ARCHIVO"]);
                        o_GENM_FILE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                    }

                    cn.Close();
                    return o_GENM_FILE_AERODROMO;
                }
            }
        }

        public T_GENM_FILE_AERODROMO prd_detalle_Documento(string XID_FILE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_MSELECT_FILE_AERODROMO", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ArchivoDigital", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_FILE_AERODROMO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_FILE_AERODROMO = new T_GENM_FILE_AERODROMO();
                        o_GENM_FILE_AERODROMO.XID_FILE_AERODROMO = CShrapEncryption.EncryptString(dr["ID_FILE_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_FILE_AERODROMO.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_FILE_AERODROMO.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"]);
                        o_GENM_FILE_AERODROMO.NOM_ARCHIVO =  DataUtil.NullString(dr["NOM_ARCHIVO"]);
                        o_GENM_FILE_AERODROMO.DESCRIPCION =  DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GENM_FILE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_FILE_AERODROMO.STR_USUARIO_REG = dr["STR_USUARIO_REG"].ToString();
                        o_GENM_FILE_AERODROMO.FEC_REG = Convert.ToDateTime(dr["FEC_REG"].ToString());
                    }

                    cn.Close();

                    return o_GENM_FILE_AERODROMO;
                }
            }
        }

        //Ayuda Visual

        public Dictionary<string, object> prd_InsertAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_InsertAyudaVisual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_TIPO_SERVICIO_AYUDA.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_TIPO_SERVICIO_AYUDA.DESCRIPCION);
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_TIPO_SERVICIO_AYUDA.NOM_ARCHIVO);
                    cmd.Parameters.Add("In_Desc_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_TIPO_SERVICIO_AYUDA.DESC_FILE);
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_TIPO_SERVICIO_AYUDA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_FecReg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_TIPO_SERVICIO_AYUDA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_TipoFile", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_TIPO_SERVICIO_AYUDA.TIPO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_UpdateAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_UpdateAyudaVisual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoServicioAyuda", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_TIPO_SERVICIO_AYUDA.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_TIPO_SERVICIO_AYUDA.DESCRIPCION);
                    cmd.Parameters.Add("In_NombreImg", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_TIPO_SERVICIO_AYUDA.NOM_ARCHIVO);
                    cmd.Parameters.Add("In_Desc_Img", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_TIPO_SERVICIO_AYUDA.DESC_FILE);
                    cmd.Parameters.Add("In_TipoFile", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_TIPO_SERVICIO_AYUDA.TIPO);
                    cmd.Parameters.Add("In_FlgEstado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_TIPO_SERVICIO_AYUDA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_FecReg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_TIPO_SERVICIO_AYUDA.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_TIPO_SERVICIO_AYUDA prd_MselectAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_MselectAyudaVisual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoServicioAyuda", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Carrusel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_TIPO_SERVICIO_AYUDA = new T_GENM_TIPO_SERVICIO_AYUDA();
                        o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_AYUDA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TIPO_SERVICIO_AYUDA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TIPO_SERVICIO_AYUDA.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.NOM_ARCHIVO = DataUtil.NullString(dr["NOM_FILE"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.LOGIN = DataUtil.NullString(dr["LOGIN"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.STR_FEC_ACT = DataUtil.NullString(dr["STR_FEC_ACT"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));
                    }

                    cn.Close();
                    return o_GENM_TIPO_SERVICIO_AYUDA;
                }
            }
        }

        public List<T_GENM_TIPO_SERVICIO_AYUDA> prd_ListaAyudaVisual(int PAGE, int PAGESIZE, string XID_AERODROMO, string TIPO_FILE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_ListaAyudaVisual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Tipo_File", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(TIPO_FILE);
                    cmd.Parameters.Add("Out_Cur_Carrusel", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_SERVICIO_AYUDA> l_GENM_TIPO_SERVICIO_AYUDA = new List<T_GENM_TIPO_SERVICIO_AYUDA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA = new T_GENM_TIPO_SERVICIO_AYUDA();
                        o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_AYUDA"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TIPO_SERVICIO_AYUDA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_TIPO_SERVICIO_AYUDA.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.NOM_ARCHIVO = DataUtil.NullString(dr["NOM_FILE"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.LOGIN = DataUtil.NullString(dr["LOGIN"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.STR_FEC_ACT = DataUtil.NullString(dr["STR_FEC_ACT"]);
                        o_GENM_TIPO_SERVICIO_AYUDA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString()));

                        l_GENM_TIPO_SERVICIO_AYUDA.Add(o_GENM_TIPO_SERVICIO_AYUDA);
                    }

                    cn.Close();
                    return l_GENM_TIPO_SERVICIO_AYUDA;
                }
            }
        }
    }
}
