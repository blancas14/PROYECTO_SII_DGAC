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
    public class T_GENM_PAC_DS_DA : BaseConexion
    {
        public T_GENM_PAC_DS prd_get_discrepancia_avsec(T_GENM_PAC_DS o_PAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_get_discrepancia_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_PAC.ID_OFICIO_INSPECCION;
                    cmd.Parameters.Add("Out_Flg_Faltante", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Estado_PAC", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Revision", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_PAC.FLG_FALTANTE = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_PAC.ID_ESTADO_PAC_DS = DataUtil.ObjectToIntTryParse(cmd.Parameters[2].Value.ToString().Trim());


                    List<T_GENM_DISCREPANCIA> l_Discrepancia = new List<T_GENM_DISCREPANCIA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
                        o_GENM_DISCREPANCIA.ID_DISCREPANCIA = DataUtil.ObjectToIntTryParse(dr["ID_DISCREPANCIA"]);
                        o_GENM_DISCREPANCIA.ID_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION"]);
                        o_GENM_DISCREPANCIA.INDICE = DataUtil.ObjectToIntTryParse(dr["INDICE"]);
                        o_GENM_DISCREPANCIA.NUM_ORDEN = DataUtil.ObjectToStringTryParse(dr["ORDEN"]);
                        o_GENM_DISCREPANCIA.OBSERVACION_DISC = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DISC"]);
                        o_GENM_DISCREPANCIA.DESCRIPCION_NORMA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_NORMA"]);
                        o_GENM_DISCREPANCIA.DOCUMENTO_SUSTENTO = DataUtil.ObjectToStringTryParse(dr["DOCUMENTO_SUSTENTO"]);
                        o_GENM_DISCREPANCIA.XFECHA_VENCIMIENTO = DataUtil.ObjectToStringTryParse(dr["FECHA_VENCIMIENTO"]);
                        o_GENM_DISCREPANCIA.VALOR_FECHA = DataUtil.ObjectToStringTryParse(dr["VALOR_FECHA"]);
                        o_GENM_DISCREPANCIA.ID_TIPO_INSP_AVSEC = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_INSPECCION"]);
                        o_GENM_DISCREPANCIA.DES_TIPO_INSP_AVSEC = DataUtil.ObjectToStringTryParse(dr["DES_TIPO_INSPECCION_AVSEC"]);
                        o_GENM_DISCREPANCIA.XFECHA_INSPECCION = DataUtil.ObjectToStringTryParse(dr["FECHA_INSPECCION"]);
                        l_Discrepancia.Add(o_GENM_DISCREPANCIA);
                    }
                    o_PAC.l_Discrepancia = l_Discrepancia;

                    List<T_GEND_DISCREPANCIA_PAC_DS> l_Discrepancia_Pac = new List<T_GEND_DISCREPANCIA_PAC_DS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_DISCREPANCIA_PAC_DS o_Discrepancia_Pac = new T_GEND_DISCREPANCIA_PAC_DS();
                        o_Discrepancia_Pac.XID_DISCREPANCIA_PAC_DS = DataUtil.ObjectToStringTryParse(CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA_PAC_DS"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Discrepancia_Pac.XID_PAC_DS = DataUtil.ObjectToStringTryParse(CShrapEncryption.EncryptString(dr["ID_PAC_DS"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Discrepancia_Pac.XFECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        o_Discrepancia_Pac.XFECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        o_Discrepancia_Pac.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_Discrepancia_Pac.ID_DISCREPANCIA = DataUtil.ObjectToIntTryParse(dr["ID_DISCREPANCIA"]);
                        l_Discrepancia_Pac.Add(o_Discrepancia_Pac);
                    }
                    o_PAC.l_T_GEND_DISCREPANCIA_PAC_DS = l_Discrepancia_Pac;

                    List<T_GEND_ARCHIVO_PAC_DS> l_Archivo = new List<T_GEND_ARCHIVO_PAC_DS>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GEND_ARCHIVO_PAC_DS o_Archivo = new T_GEND_ARCHIVO_PAC_DS();
                        o_Archivo.XID_ARCHIVO_PAC_DS = DataUtil.ObjectToStringTryParse(CShrapEncryption.EncryptString(dr["ID_ARCHIVO_PAC_DS"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Archivo.XID_DISCREPANCIA_PAC_DS = DataUtil.ObjectToStringTryParse(CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA_PAC_DS"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        o_Archivo.ID_ARCHIVO_PAC_DS = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_PAC_DS"]);
                        o_Archivo.ID_DISCREPANCIA = DataUtil.ObjectToIntTryParse(dr["ID_DISCREPANCIA"]);
                        l_Archivo.Add(o_Archivo);
                    }
                    o_PAC.l_T_GEND_ARCHIVO_PAC_DS = l_Archivo;

                    List<T_GEND_REVISION_PAC_DS> l_Revision = new List<T_GEND_REVISION_PAC_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GEND_REVISION_PAC_DS o_Revision = new T_GEND_REVISION_PAC_DS();
                        o_Revision.XID_REVISION_PAC_DS = DataUtil.ObjectToStringTryParse(CShrapEncryption.EncryptString(dr["ID_REVISION_PAC_DS"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Revision.XID_DISCREPANCIA_PAC_DS = DataUtil.ObjectToStringTryParse(CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA_PAC_DS"].ToString().Trim(), VariablesWeb.AuthKey));
                        o_Revision.ID_ESTADO_REV_PAC_DS = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_REV_PAC_DS"]);
                        o_Revision.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Revision.ID_DISCREPANCIA = DataUtil.ObjectToIntTryParse(dr["ID_DISCREPANCIA"]);
                        o_Revision.NUM_VERSION = DataUtil.ObjectToIntTryParse(dr["NUM_VERSION"]);
                        l_Revision.Add(o_Revision);
                    }
                    o_PAC.l_T_GEND_REVISION_PAC_DS = l_Revision;

                    cn.Close();
                    return o_PAC;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_pac_ds(T_GENM_PAC_DS o_Pac)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_insertar_pac_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Pac_Ds", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Discrepancia_Ds", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg_Envio", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Estado_Pac", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Num_Oficio", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Num_Pac", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    /*Datos del Suceso*/
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Pac.ID_OFICIO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.ID_INSPECCION;
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.ID_DISCREPANCIA;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.FECHA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.FECHA_FIN).Date;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Pac.o_T_GEND_DISCREPANCIA_PAC_DS.OBSERVACION;
                    cmd.Parameters.Add("In_Flg_Enviar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Pac.FLG_ENVIAR);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Pac.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Pac.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Pac.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Pac", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Discrepancia_Pac", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("envio", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("Id_Estado_Pac", cmd.Parameters[5].Value.ToString().Trim());
                    result.Add("Numero_Oficio", cmd.Parameters[6].Value.ToString().Trim());
                    result.Add("Numero_Pac", cmd.Parameters[7].Value.ToString().Trim());

                    return result;


                }
            }

        }

        public T_GENM_PAC_DS prd_get_busqueda_avsec(int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_get_busqueda_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Oficio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PAC_DS o_PAC = new T_GENM_PAC_DS();

                    List<T_GENM_OFICIO_INSPECCION> l_Oficio = new List<T_GENM_OFICIO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OFICIO_INSPECCION o_Oficio = new T_GENM_OFICIO_INSPECCION();
                        o_Oficio.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_INSPECCION"]);
                        o_Oficio.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Oficio.NUM_OFICIO = DataUtil.ObjectToStringTryParse(dr["NUMERO_OFICIO"]);
                        l_Oficio.Add(o_Oficio);
                    }
                    o_PAC.l_T_GENM_OFICIO_INSPECCION = l_Oficio;

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
                        o_TMAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_TMAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_Ano.Add(o_TMAE_ANO);
                    }
                    o_PAC.l_T_MAE_ANO = l_Ano;

                    List<T_GENM_PERSONA_JURIDICA> l_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Empresa.Add(o_Empresa);
                    }
                    o_PAC.l_T_GENM_PERSONA_JURIDICA = l_Empresa;

                    cn.Close();
                    return o_PAC;
                }
            }
        }

        public T_GENM_PAC_DS prd_get_correo(int In_CT, int Id_Oficio_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_get_correo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = In_CT;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Oficio_Inspeccion;
                    cmd.Parameters.Add("Out_Correo_DGAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PAC_DS o_Pac_Correo = new T_GENM_PAC_DS();


                    List<T_GENM_USUARIO> l_Usuario_Dgac = new List<T_GENM_USUARIO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_Correo = new T_GENM_USUARIO();
                        o_Correo.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        l_Usuario_Dgac.Add(o_Correo);
                    }
                    o_Pac_Correo.l_T_GENM_USUARIO_DGAC = l_Usuario_Dgac;

                    List<T_GENM_USUARIO> l_Usuario_User = new List<T_GENM_USUARIO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_USUARIO o_Correo = new T_GENM_USUARIO();
                        o_Correo.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_Correo.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        o_Correo.CORREO_USUARIO = DataUtil.ObjectToStringTryParse(dr["CORREO_AVSEC"]);
                        l_Usuario_User.Add(o_Correo);
                    }
                    o_Pac_Correo.l_T_GENM_USUARIO_USER = l_Usuario_User;

                    cn.Close();

                    return o_Pac_Correo;
                }
            }
        }
        public T_GENM_PAC_DS prd_get_pac_ds(string Id_Oficio_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PAC_VIGILANCIA.prd_get_pac_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PAC_DS o_Pac = new T_GENM_PAC_DS();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Pac.ID_PAC_DS = DataUtil.ObjectToIntTryParse(dr["ID_PAC_DS"]);
                        o_Pac.NUM_PAC = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Pac.ID_OFICIO_INSPECCION = DataUtil.ObjectToIntTryParse(dr["ID_OFICIO_INSPECCION"]);
                    }
                    
                    cn.Close();
                    return o_Pac;
                }
            }
        }
    }
}
