using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_COORDINACION_TECNICA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar la coordinación técnica*/
        public List<T_GENM_COORDINACION_TECNICA> prd_pagina_coordinacion_tecnica(string Filtro_Descripcion, string Filtro_Direccion, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_coordina_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Filtro_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro_Direccion.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Coordinaciontecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACIONTECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACIONTECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACIONTECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_COORDINACIONTECNICA.DESCRIPCIONDIRMTC = dr["DESCRIPCIONDIRECMTC"].ToString().Trim();
                        o_TGENM_COORDINACIONTECNICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_COORDINACIONTECNICA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_COORDINACIONTECNICA.Add(o_TGENM_COORDINACIONTECNICA);
                    }

                    cn.Close();
                    return l_GENM_COORDINACIONTECNICA;
                }
            }
        }
        /*Permite listar la coordinación técnica por el identificador propiop de la coordinación técnica*/
        public T_GENM_COORDINACION_TECNICA prd_detalle_coordinacion_tecnica(T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_coordina_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdCoordinaciontecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_COORDINACIONTECNICA.XCOORDINACIONTECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Coordinaciontecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_COORDINACION_TECNICA obj_TGENM_COORDINACIONTECNICA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_COORDINACIONTECNICA = new T_GENM_COORDINACION_TECNICA();
                        obj_TGENM_COORDINACIONTECNICA.ID_COORDINACION_TECNICA = 0;
                        obj_TGENM_COORDINACIONTECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_COORDINACIONTECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_COORDINACIONTECNICA.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_COORDINACIONTECNICA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_COORDINACIONTECNICA;

                }
            }
        }
        /*Permite insertar la coordinación técnica*/
        public bool prd_inserta_coordinacion_tecnica(T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_coordina_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_COORDINACIONTECNICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.FEC_ACT;
                    cmd.Parameters.Add("In_IdDireccionmtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_COORDINACIONTECNICA.XDIRECCIONMTC, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;

                }
            }
        }
        /*Permite actualizar la coordinación técnica*/
        public bool prd_actualiza_coordinacion_tecnica(T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_coordina_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdCoordinaciontecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_COORDINACIONTECNICA.XCOORDINACIONTECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_COORDINACIONTECNICA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_COORDINACIONTECNICA.FEC_ACT;
                    cmd.Parameters.Add("In_IdDireccionmtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_COORDINACIONTECNICA.XDIRECCIONMTC, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();
                    return true;

                }
            }
        }
        /*Permite listar el giro*/
        public List<T_GENM_GIRO> prd_select_giro(T_GENM_COORDINACION_TECNICA o_GENM_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_select_giro_x_coordina_tec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordina_tec", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_GENM_GIRO = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_GENM_GIRO = new T_GENM_GIRO();
                        o_GENM_GIRO.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_GENM_GIRO.ID_COORDINACIONTEC_GIRO = Convert.ToInt32(dr["ID_COORDINACIONTEC_GIRO"]);
                        o_GENM_GIRO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_GIRO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));

                        l_GENM_GIRO.Add(o_GENM_GIRO);
                    }

                    cn.Close();
                    return l_GENM_GIRO;
                }
            }
        }

        /*Permite listar la coordinacion tecnica*/
        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion2()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coordinacion2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_COORDINACION_TECNICA.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return l_GENM_COORDINACION_TECNICA;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordi_in_giro(string ID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_coordi_in_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Coordi_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> Coordinaciones = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_Coordinacion = new T_GENM_COORDINACION_TECNICA();
                        o_Coordinacion.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_Coordinacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Coordinacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Coordinaciones.Add(o_Coordinacion);
                    }

                    cn.Close();
                    return Coordinaciones;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_lista_ct_rpt()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_lista_ct_rpt", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Coordinacion_Rpt", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString().Trim());
                        l_GENM_COORDINACION_TECNICA.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return l_GENM_COORDINACION_TECNICA;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_get_anio_pv_ct( string In_Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_anio_pv_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Ano.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_CT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"].ToString().Trim());
                        l_GENM_COORDINACION_TECNICA.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return l_GENM_COORDINACION_TECNICA;
                }
            }
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_lista_coordinacion(int Id_Anio, int Id_Direccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_coordinacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Anio;
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Direccion;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim());
                        l_GENM_COORDINACION_TECNICA.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return l_GENM_COORDINACION_TECNICA;
                }
            }
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_lista_coordinacion_oaci(int Id_Direccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_coordinacion_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Direccion;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA_RRHH"].ToString().Trim());
                        l_GENM_COORDINACION_TECNICA.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return l_GENM_COORDINACION_TECNICA;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_ct_rai()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_select_ct_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();
                        o_TGENM_COORDINACION_TECNICA.XCOORDINACIONTECNICA = CShrapEncryption.EncryptString(dr["ID_COORDINACION_TECNICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_COORDINACION_TECNICA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        o_TGENM_COORDINACION_TECNICA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_COORDINACION_TECNICA.Add(o_TGENM_COORDINACION_TECNICA);
                    }

                    cn.Close();
                    return l_GENM_COORDINACION_TECNICA;
                }
            }
        }

    }
}
