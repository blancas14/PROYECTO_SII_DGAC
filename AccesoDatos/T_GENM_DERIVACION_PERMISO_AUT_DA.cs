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
    public class T_GENM_DERIVACION_PERMISO_AUT_DA : BaseConexion
    {
        /*LISTA LOS COLABORADORES DISPONIBLES PARA LA DERIVACION*/
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Lista_Colaborador_Deriva()
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_COLABORADOR_DERIVA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }
                            
                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERTA_DERIVACION_ORIGEN(T_GENM_DERIVACION_PERMISO_AUT objDerivacion, string L_AreaColaboradora)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERTA_DERIVACION_ORIGEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDerivacion.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objDerivacion.OBSERVACION.ToUpper());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objDerivacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDerivacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDerivacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDerivacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDerivacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_AreaColaboradora", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(L_AreaColaboradora);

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

        public T_GENM_DERIVACION_PERMISO_AUT Prd_Mselect_Derivacion_Permiso_Aut(T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT_FINAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_DERIVA_PERMISO_AUT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_DerivacionPermiso_AUT", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_DERIVACION_PERMISO_AUT, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_DerivacionPermiso_AUT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL = new T_GENM_DERIVACION_PERMISO_AUT();
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_DERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_DERIVACION_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.OBSERVACION = DataUtil.NullString(dr["OBSERVACION"].ToString());
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.FEC_REG = Convert.ToDateTime(dr["FEC_REG"]);
                        o_GENM_DERIVACION_PERMISO_AUT_FINAL.USUARIO_SOLICITA = DataUtil.NullString(dr["USUARIO_SOLICITA"].ToString());
                    }

                    return o_GENM_DERIVACION_PERMISO_AUT_FINAL;

                }
            }
        }

        /*LISTA LA SITUACION DE COLABORACION EN LAS SOLICITUDES DE PERMISO DE VUELO*/

        public T_GENM_DERIVACION_PERMISO_AUT Prd_Situacion_Solicitud_PVN(string xid_permiso_Vuelo = "", string xid_AreaEvaluadora = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_SITUACION_SOLICITUD_PVN", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PermisoAUT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_permiso_Vuelo, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Area_EvaluacionAUT", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_AreaEvaluadora, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_DerivacionPermiso_AUT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();

                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    { 
                        o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                        o_GENM_DERIVACION_PERMISO_AUT.XID_DERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr["ID_DERIVACION_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT.XID_PERMISO_VUELO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_DERIVACION_PERMISO_AUT.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_GENM_DERIVACION_PERMISO_AUT.FEC_REG = Convert.ToDateTime(dr["FEC_REG"].ToString());
                        o_GENM_DERIVACION_PERMISO_AUT.USUARIO_SOLICITA = dr["USUARIO_SOLICITA"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.ID_PV_AREA_EVALUACION = Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString());
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FLG_RESPONDIDO = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_RESPONDIDO"].ToString()));
                                o_GENM_AUTOR_EVALUACION_AUT.XID_HDERIVACION_PERMISO_AUT = CShrapEncryption.EncryptString(dr1["ID_HDERIVACION_PERMISO_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.FLG_APROBADO = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_APROBADO"].ToString()));
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }

                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }

        //LISTA COLABORADOR JEFE
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Lista_Colaborador_Deriva_Jefe()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_COLABORA_DERIVA_JEFE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_DCA", OracleDbType.Int32, ParameterDirection.Input).Value = (int)EnumJefeArea.DCA;
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }

                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }

        //INSERTA LA DERIVACION AL JEFE
        public Dictionary<string, object> Prd_Inserta_Derivacion_Jefe(T_GENM_DERIVACION_PERMISO_AUT objDerivacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_INSERTA_DERIVACION_JEFE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_DCA", OracleDbType.Int32, ParameterDirection.Input).Value = (int)EnumJefeArea.DCA;
                    cmd.Parameters.Add("In_Id_PermisoVuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objDerivacion.XID_PERMISO_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objDerivacion.OBSERVACION.ToUpper());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objDerivacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objDerivacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objDerivacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objDerivacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objDerivacion.FEC_ACT;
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

        /// <summary>
        /// HISTORIAL DE DERIVACIONES
        /// </summary>
        /// <param name="XID_PERMISO_VUELO"></param>
        /// <param name="DateDeriva"></param>
        /// <returns></returns>
        public T_GENM_DERIVACION_PERMISO_AUT Prd_Lista_Colaborador_H_Deriva(string XID_PERMISO_VUELO, string DateDeriva)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_MSELECT_COLABORA_H_DERIVA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERMISO_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Deriva", OracleDbType.Varchar2, ParameterDirection.Input).Value = DateDeriva;
                    cmd.Parameters.Add("Out_Cur_Area_Evlua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario_Evalua", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_DERIVACION_PERMISO_AUT o_GENM_DERIVACION_PERMISO_AUT = new T_GENM_DERIVACION_PERMISO_AUT();
                    List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new List<T_MAE_PV_AREA_EVALUACION>();
                    T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = null;
                    List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = null;
                    T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                        o_T_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_EVALUACION_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        l_GENM_AUTOR_EVALUACION_AUT = new List<T_GENM_PV_AUTOR_EVALUACION>();

                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {

                            if (Convert.ToInt32(dr["ID_AREA_EVALUACION_AUT"].ToString()) == Convert.ToInt32(dr1["ID_AREA_EVALUACION_AUT"].ToString()))
                            {
                                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AUTOR_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.XID_USUARIO = CShrapEncryption.EncryptString(dr1["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.LOGIN = dr1["LOGIN"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.FOTO = "data:image/png;base64,";
                                o_GENM_AUTOR_EVALUACION_AUT.NOMBRE_EVALUADOR = dr1["NOMBRE_COMPLETO"].ToString();
                                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AREA_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_AREA_EVALUACION_AUT"].ToString(), VariablesWeb.AuthKey);
                                o_GENM_AUTOR_EVALUACION_AUT.COORDINACION = dr1["DESC_COORDINACION"].ToString();
                                l_GENM_AUTOR_EVALUACION_AUT.Add(o_GENM_AUTOR_EVALUACION_AUT);
                            }

                        }

                        o_T_MAE_AREA_EVALUACION_AUT.l_GENM_PV_AUTOR_EVALUACION = l_GENM_AUTOR_EVALUACION_AUT;

                        l_MAE_AREA_EVALUACION_AUT.Add(o_T_MAE_AREA_EVALUACION_AUT);
                    }

                    o_GENM_DERIVACION_PERMISO_AUT.l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT;

                    return o_GENM_DERIVACION_PERMISO_AUT;
                }
            }
        }


    }
}
