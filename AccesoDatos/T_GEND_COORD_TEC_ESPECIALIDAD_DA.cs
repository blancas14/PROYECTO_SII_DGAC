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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_COORD_TEC_ESPECIALIDAD_DA :  BaseConexion
    {

        //ESPECIALIDAD PARA LAS DIRECCIONES / COORDINACIONES
        public T_GEND_COORD_TEC_ESPECIALIDAD PRD_MSELECT_COORDITEC_ESPEC(string XID_DIRECCION_COORDINACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_COORDITEC_ESPEC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DireccionCoordinación", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Dir_coord", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coord_Tec_Espcialidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Especialidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_COORD_TEC_ESPECIALIDAD o_GEND_COORD_TEC_ESPECIALIDAD = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    //DATOS DE LA DIRECCION / COORDINACION
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_COORD_TEC_ESPECIALIDAD = new T_GEND_COORD_TEC_ESPECIALIDAD();
                        o_GEND_COORD_TEC_ESPECIALIDAD.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_COORD_TEC_ESPECIALIDAD.DESC_DIRECCION = dr["DESC_DIRECCION"].ToString().Trim();
                        o_GEND_COORD_TEC_ESPECIALIDAD.DESC_COORDINACION = dr["DESC_COORDINACION"].ToString().Trim();
                    }
                    if (o_GEND_COORD_TEC_ESPECIALIDAD!=null)
                    {
                        List<string> l_Especialidad = new List<string>();
                        string _especialidad = "";
                        //DATOS DE LA ESPECIALIDADES DE LA COORDINACION
                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {
                            _especialidad = CShrapEncryption.EncryptString(dr1["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                            l_Especialidad.Add(_especialidad);
                        }
                        
                        o_GEND_COORD_TEC_ESPECIALIDAD.XID_ESPECIALIDAD = l_Especialidad;
                    }

                    //DATOS DE LA ESPECIALIDADES
                    List<T_MAE_ESPECIALIDAD> l_MAE_ESPECIALIDAD = new List<T_MAE_ESPECIALIDAD>();
                    T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD = null;
                    foreach (DataRow dr2 in ds.Tables[2].Rows)
                    {
                        o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                        o_MAE_ESPECIALIDAD.XID_ESPECIALIDAD = CShrapEncryption.EncryptString(dr2["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_ESPECIALIDAD.DESCRIPCION = dr2["DESCRIPCION"].ToString().Trim();
                        l_MAE_ESPECIALIDAD.Add(o_MAE_ESPECIALIDAD);
                    }

                    o_GEND_COORD_TEC_ESPECIALIDAD.l_MAE_ESPECIALIDAD = l_MAE_ESPECIALIDAD;
                    

                    
                    return o_GEND_COORD_TEC_ESPECIALIDAD;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_ESPECIALIDAD(T_GEND_COORD_TEC_ESPECIALIDAD o_GEND_COORD_TEC_ESPECIALIDAD, XElement xEleEspecialidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_ASOC_ESPECIALIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_COORD_TEC_ESPECIALIDAD.XID_DIRECCION_COORDINACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GEND_COORD_TEC_ESPECIALIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_COORD_TEC_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_COORD_TEC_ESPECIALIDAD.FEC_REG;
                    cmd.Parameters.Add("In_EleEspecialidad", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleEspecialidad.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;
                }
            }
        }

        //ESPECIALIDAD PARA LOS CURSOS DE CAPACITACION

        //--las especialidades disponible spor la coordinacion
        public List<T_GEND_COORD_TEC_ESPECIALIDAD> PRD_PAG_ESPEC_DISP_ASOC(string XID_DPROGRAMA_CAPACITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_ESPEC_DISP_ASOC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DPrograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DPROGRAMA_CAPACITACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Esp_DIsp_Asoc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_COORD_TEC_ESPECIALIDAD> l_GEND_COORD_TEC_ESPECIALIDAD = new List<T_GEND_COORD_TEC_ESPECIALIDAD>();
                    T_GEND_COORD_TEC_ESPECIALIDAD o_GEND_COORD_TEC_ESPECIALIDAD = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_COORD_TEC_ESPECIALIDAD = new T_GEND_COORD_TEC_ESPECIALIDAD();
                        o_GEND_COORD_TEC_ESPECIALIDAD.XID_COORD_TEC_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_COORD_TEC_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_COORD_TEC_ESPECIALIDAD.XESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_COORD_TEC_ESPECIALIDAD.STR_ESPECIALIDAD = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_GEND_COORD_TEC_ESPECIALIDAD.FLG_CHECK = Convert.ToBoolean(Convert.ToInt16((dr["FLG_CHECK"].ToString())));
                        l_GEND_COORD_TEC_ESPECIALIDAD.Add(o_GEND_COORD_TEC_ESPECIALIDAD);
                    }

                    return l_GEND_COORD_TEC_ESPECIALIDAD;
                }
            }
        }
        //--las especialidad aosociadas por la coordinacion
        public List<T_MAE_ESPECIALIDAD> PRD_PAG_CONFIG_PROG_ESPEC(string XID_DPROGRAMA_CAPACITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_CONFIG_PROG_ESPEC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DPrograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DPROGRAMA_CAPACITACION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Config_Prog_Espec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESPECIALIDAD> l_MAE_ESPECIALIDAD = new List<T_MAE_ESPECIALIDAD>();
                    T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                        o_MAE_ESPECIALIDAD.XID_ESPECIALIDAD = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_ESPECIALIDAD.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        l_MAE_ESPECIALIDAD.Add(o_MAE_ESPECIALIDAD);
                    }

                    return l_MAE_ESPECIALIDAD;
                }
            }
        }

        //INSERTA LA ASOCIACION DE ESPECIALIDADES
        public Dictionary<string, object> PRD_INSERT_CONFIG_PRG_ESPEC(T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD, XElement In_xEleCoord_Tec_Espc)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_CONFIG_PRG_ESPEC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_DPrograma_Especialidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_xEleCoord_Tec_Espc", OracleDbType.XmlType, ParameterDirection.Input).Value = In_xEleCoord_Tec_Espc.ToString();
                    cmd.Parameters.Add("In_Id_UsuarioReg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_PROGRAMA_ESPECIALIDAD.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());
                    return result;
                }
            }
        }
    }
}
