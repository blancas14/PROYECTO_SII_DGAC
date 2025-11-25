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
    public class T_GENM_BANDEJA_IDE_DA : BaseConexion
    {
        public List<T_GENM_BANDEJA_IDE> prd_pagina_persona_ide(string nombre_completo, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_pagina_persona_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = nombre_completo.Trim().ToUpper();
                    //cmd.Parameters.Add("In_Tipo_Contrato", OracleDbType.Varchar2, ParameterDirection.Input).Value = tipo_contrato;
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA_IDE> l_T_GENM_BANDEJA_IDE = new List<T_GENM_BANDEJA_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA_IDE o_T_GENM_BANDEJA_IDE = new T_GENM_BANDEJA_IDE();
                        o_T_GENM_BANDEJA_IDE.XID_BANDEJA_IDE = CShrapEncryption.EncryptString(dr["ID_BANDEJA_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_BANDEJA_IDE.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_BANDEJA_IDE.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_BANDEJA_IDE.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString();
                        o_T_GENM_BANDEJA_IDE.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_BANDEJA_IDE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_T_GENM_BANDEJA_IDE.Add(o_T_GENM_BANDEJA_IDE);
                    }

                    cn.Close();
                    return l_T_GENM_BANDEJA_IDE;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_persona_ide(BERegistrarUsuarioIDE o_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_persona_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_NACIONALIDAD;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Usuario.o_T_GENM_PERSONA_NATURAL.FECHA_NACIMIENTO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Usuario.FEC_REG;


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

        public Dictionary<string, object> prd_inserta_usuario_ide(BERegistrarUsuarioIDE o_Usuario, XElement xEleAcceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_usuario_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ins_Empresa", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Bandeja_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Usuario.XID_BANDEJA_IDE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.ID_PERSONA_NATURAL;
                    //cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_INSPECTOR;                    
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.ID_PERSONA_JURIDICA;                    
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_CARGO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_Usuario.o_T_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.LOGIN.Trim().ToUpper();                    
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Usuario.FEC_REG;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Usuario.FECHA_CADUCIDAD);
                    cmd.Parameters.Add("In_Id_Cargo_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_CARGO_IDE;
                    cmd.Parameters.Add("In_Xml_Acceso", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAcceso.ToString();
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Insp_Eval", cmd.Parameters[2].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_usuario_ide(BERegistrarUsuarioIDE o_Usuario, XElement xEleAcceso)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_update_usuario_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ins_Empresa_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Usuario.XID_INS_EMPRESA_IDE, VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.ID_PERSONA_NATURAL;
                    //cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_CARGO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_Usuario.o_T_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Usuario.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Clave", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.FLG_CLAVE;
                    cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Usuario.FECHA_CADUCIDAD);
                    cmd.Parameters.Add("In_Id_Cargo_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_CARGO_IDE;
                    cmd.Parameters.Add("In_Xml_Acceso", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleAcceso.ToString();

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

        public Dictionary<string, object> prd_baja_usuario_ide(BERegistrarUsuarioIDE o_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_baja_usuario_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ins_Empresa_Ide", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Usuario.XID_INS_EMPRESA_IDE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Usuario.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Usuario.FLG_ESTADO).ToString();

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

        public List<T_GENM_BANDEJA_IDE> prd_rpt_user_ide()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_rpt_user_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANDEJA_IDE> l_T_GENM_BANDEJA_IDE = new List<T_GENM_BANDEJA_IDE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANDEJA_IDE o_T_GENM_BANDEJA_IDE = new T_GENM_BANDEJA_IDE();
                        o_T_GENM_BANDEJA_IDE.XID_BANDEJA_IDE = CShrapEncryption.EncryptString(dr["ID_BANDEJA_IDE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_BANDEJA_IDE.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_BANDEJA_IDE.TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["TIPO_DOCUMENTO"]);
                        o_T_GENM_BANDEJA_IDE.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_T_GENM_BANDEJA_IDE.EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_T_GENM_BANDEJA_IDE.FECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECH_CADUCIDAD"]);
                        o_T_GENM_BANDEJA_IDE.ESTADO_USUARIO = DataUtil.ObjectToStringTryParse(dr["ESTADO_USUARIO"]);
                        o_T_GENM_BANDEJA_IDE.NRO_CORRELATIVO = DataUtil.ObjectToStringTryParse(dr["NRO_CORRELATIVO"]);
                        o_T_GENM_BANDEJA_IDE.TIPO_IDE = DataUtil.ObjectToStringTryParse(dr["TIPO_IDE"]);

                        l_T_GENM_BANDEJA_IDE.Add(o_T_GENM_BANDEJA_IDE);
                    }

                    cn.Close();
                    return l_T_GENM_BANDEJA_IDE;
                }
            }
        }

    }
}
