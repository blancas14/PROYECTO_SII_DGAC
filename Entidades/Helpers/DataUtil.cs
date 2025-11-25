using dotless.Core.Parser.Functions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Entidades.Helpers
{
    public static class DataUtil
    {
        public static string NullString(object obj)
        {
            if (obj == null)
            {
                obj = string.Empty;
            }

            return obj.ToString().Trim();
        }
        public static string NullStringUpper(object obj)
        {
            if (obj == null)
            {
                obj = string.Empty;
            }

            return obj.ToString().ToUpper().Trim();
        }
        public static Int64 ObjectToInt64(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? 0 : Convert.ToInt64(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static Int16 ObjectToInt16(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value)) ? Int16.MinValue : Convert.ToInt16(obj);
        }
        public static int ObjectToInt32(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? 0 : Convert.ToInt32(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static char ObjectToChar(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? ' ' : Convert.ToChar(obj);
            }
            catch (Exception)
            {
                return ' ';
            }
        }
        public static decimal ObjectToDecimal(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? 0.00M : Convert.ToDecimal(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static int ObjectToInt(object obj)
        {
            return ObjectToInt32(obj);
        }
        public static double ObjectToDouble(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? 0 : Convert.ToDouble(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static string ObjectToString(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? string.Empty : Convert.ToString(obj);

            }
            catch (Exception)
            {
                return string.Empty;
            }

        }
        public static DateTime ObjectToDateTime(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? DateTime.MinValue : Convert.ToDateTime(obj, new CultureInfo(ConfigurationManager.AppSettings.Get("cultureGP")));
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
            
        }
        public static string DateToStrDMY(object obj)
        {
            try
            {
                if (obj == null || obj == DBNull.Value)
                {
                    return string.Empty;
                }
                else
                {
                    if (Convert.ToDateTime(obj).ToString("dd'/'MM'/'yyyy").Equals("01/01/1900") || Convert.ToDateTime(obj).ToString("dd'/'MM'/'yyyy").Equals("01/01/0001"))
                    {
                        return string.Empty;
                    }
                    else
                    {
                        try
                        {
                            return Convert.ToDateTime(obj).ToString("dd'/'MM'/'yyyy");
                        }
                        catch
                        {
                            return string.Empty;
                        }
                    }
                }
            }
            catch
            {
                return string.Empty;
            }
        }
        
        public static DateTime StrToDateDMY(object obj)
        {
            try
            {
                if (obj == null)
                {
                    return Convert.ToDateTime("01/01/1900");
                }
                else
                {

                    return Convert.ToDateTime(obj);
                }
            }
            catch
            {
                return Convert.ToDateTime("01/01/1900");
            }
        }

        public static DateTime? ObjectToDateTimeNull(object obj)
        {
            if (obj == null || obj == DBNull.Value) return null; else return Convert.ToDateTime(obj);
        }
        public static DateTime? ObjectToDateTimeNullVacio(object obj)
        {
            if (obj == null || obj == DBNull.Value || obj.Equals("")) return null; else return Convert.ToDateTime(obj);
        }
        public static Decimal? ObjectToDecimalNull(object obj)
        {
            if (obj == null || obj == DBNull.Value) return null; else return Convert.ToDecimal(obj);
        }
        public static string ObjectToDateTimeStringNull(object obj)
        {
            if (obj == null || obj == DBNull.Value) return ""; else return Convert.ToDateTime(obj).ToString("yyyyMMdd");
        }
        public static DateTime StringToDateTime(string str)
        {
            return (string.IsNullOrEmpty(str)) ? DateTime.MinValue : Convert.ToDateTime(str);
        }
        public static byte ObjectToByte(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? byte.MinValue : Convert.ToByte(obj);
            }
            catch (Exception)
            {
                return byte.MinValue;
            }
        }
        public static int StringToInt(string str)
        {
            return (string.IsNullOrEmpty(str)) ? 0 : Convert.ToInt32(str);
        }
        public static string IntToString(int int1)
        {
            return ((int1 == 0)) ? "" : Convert.ToString(int1);
        }
        public static string ObjectDecimalToStringFormatMiles(object obj)
        {
            return ObjectToDecimal(obj).ToString("#,#0.00");
        }
        public static string BoolToString(bool flag)
        {
            return flag ? "1" : "0";
        }
        public static bool StringToBool(string flag)
        {
            return flag == "1";
        }
        public static string ObjectNullToString(object obj)
        {
            return (string.IsNullOrEmpty(ObjectToString(obj))) ? "0" : obj.ToString();
        }
        public static string ObjectToStringTime(object obj)
        {
            return ((obj == null) || (obj == DBNull.Value)) ? "" : Convert.ToString(obj);
        }
        public static string ObjectToDTStringNull(object obj)
        {
            if (obj == null || obj == DBNull.Value) return null; else return Convert.ToDateTime(obj).ToString("hh:MM:ss");
        }

        public static string ObjectToDTString(object obj)
        {
            if (obj == null || obj == DBNull.Value) return ""; else return Convert.ToDateTime(obj).ToString("hh:MM:ss");
        }

        public static string ObjectToDTimeString(object obj)
        {
            if (obj == null || obj == DBNull.Value) return ""; else return Convert.ToDateTime(obj).ToLongTimeString().Substring(0, 8);
        }

        public static string ObjectToDateTimeStringNullGeneral(object obj)
        {
            if (obj == null || obj == DBNull.Value)
                return "";
            else
            {
                if (Convert.ToDateTime(obj).ToShortDateString().Substring(0, 10) == "01/01/1900")
                    return "";
                else
                    return Convert.ToDateTime(obj).ToString("yyyyMMdd");
            }
        }

        public static T XmlToObject<T>(string value)
        {
            try
            {
                if (String.IsNullOrEmpty(value))
                {
                    return default(T);
                }

                XmlSerializer serializer = new XmlSerializer(typeof(T));

                using (TextReader reader = new StringReader(value))
                {
                    T result = (T)serializer.Deserialize(reader);

                    return result;
                }
            }
            catch (Exception)
            {
                return default(T);
            }
        }

        #region TryParse
        public static DateTime StringObjectToDateTime(string obj)
        {
            DateTime Temp;
            if (obj == null)
                Temp = DateTime.MinValue;
            else
                try { Temp = Convert.ToDateTime(obj); }
                catch { Temp = DateTime.MinValue; }
            return Temp;
        }
        public static string ObjectBooleanToString(object obj)
        {
            string Temp;
            if (obj == null)
                Temp = "0";
            else
                try { Temp = Convert.ToInt16(obj).ToString(); }
                catch { Temp = "0"; }
            return Temp;
        }
        public static bool ObjectStringToBoolean(object obj)
        {
            bool Temp;
            if (obj == null)
                Temp = false;
            else
                try { Temp = Convert.ToBoolean(Convert.ToInt16(obj)); }
                catch { Temp = false; }
            return Temp;
        }
        public static bool ObjectToBoolean(object obj)
        {
            bool Temp;
            if ((obj == null) || (obj == DBNull.Value))
                Temp = false;
            else
                try { Temp = Convert.ToBoolean(obj); }
                catch { Temp = false; }
            return Temp;
        }
        public static DateTime ObjectToDateTimeTryParse(object obj)
        {
            DateTime Temp;
            if (obj == null)
                Temp = DateTime.MinValue;
            else
                try { Temp = Convert.ToDateTime(obj); }
                catch { Temp = DateTime.MinValue; }
            return Temp;
        }

        public static int ObjectToIntTryParse(object obj)
        {
            int Temp;
            if (obj == null)
                Temp = 0;
            else
                try { Temp = Convert.ToInt32(obj); }
                catch { Temp = 0; }
            return Temp;
        }
        public static Int64 ObjectToInt64TryParse(object obj)
        {
            Int64 Temp;
            if (obj == null)
                Temp = 0;
            else
                try { Temp = Convert.ToInt64(obj); }
                catch { Temp = 0; }
            return Temp;
        }
        public static decimal ObjectToDecimalTryParse(object obj)
        {
            decimal Temp;
            if (obj == null)
                Temp = decimal.MinValue;
            else
                try { Temp = Convert.ToDecimal(obj); }
                catch { Temp = decimal.MinValue; }
            return Temp;
        }
        public static string ObjectToStringTryParse(object obj)
        {
            string Temp;
            if (obj == null)
                Temp = string.Empty;
            else
                try { Temp = obj.ToString().Trim(); }
                catch { Temp = string.Empty; }
            return Temp;
        }

        public static string ObjectToStringDepartamento(object obj)
        {
            string Temp;
            if (obj == null)
                Temp = string.Empty;
            else
                try { Temp = obj.ToString().Trim().Substring(0,2); }
                catch { Temp = string.Empty; }
            return Temp;
        }

        public static string ObjectToStringProvincia(object obj)
        {
            string Temp;
            if (obj == null)
                Temp = string.Empty;
            else
                try { Temp = obj.ToString().Trim().Substring(0, 4); }
                catch { Temp = string.Empty; }
            return Temp;
        }

        public static DateTime DateMorTime(DateTime obj, DateTime oTime)
        {
            try
            {
                TimeSpan oNewTime = new TimeSpan();
                if (TimeSpan.TryParse(oTime.ToShortTimeString(), out oNewTime))
                {
                    obj = (Convert.ToDateTime(obj.ToShortDateString())).Add(oNewTime);
                }
                return obj;
            }
            catch
            {
                return obj;
            }
        }
        #endregion TryParse

        public static string GetString8FromDateTime(DateTime dt)
        {
            return string.Concat(dt.Year, dt.Month.ToString().PadLeft(2, '0'), dt.Day.ToString().PadLeft(2, '0'));
        }


        public static string StringReturnNotNull(string Value)
        {
            return string.IsNullOrEmpty(Value) ? "" : Value;
        }
        public static string StringReturnNotCero(string Value)
        {
            return (Value != null && Value != "0") ? Value : "";
        }

        public static string StringReturnCero(string Value)
        {
            return (Value == null || Value == "") ? "0" : Value;
        }

        public static string StringReturnNull(string obj)
        {
            try
            {
                return (obj == "") ? null : obj;

            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
        public static int? ObjectToIntNull(object obj)
        {
            if (obj == null || obj == DBNull.Value) return null; else return Convert.ToInt32(obj);
        }

        public static bool IsValidEmail(string strIn)
        {
            // Return true if strIn is in valid e-mail format.
            try
            {
                return Regex.IsMatch(strIn, @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");

            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsValidMatriculaAeronave(string strIn)
        {
            // Return true if strIn is in valid e-mail format.
            try
            {
                return Regex.IsMatch(strIn, @"^(?!-)[a-zA-Z0-9\-]*(?<!-)$");

            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsValidLogin(string strIn)
        {
            // Return true if strIn is in valid e-mail format.
            bool flag = false;
            var str = "";
            int cont = 0;
            try
            {
                Regex reg = new Regex("[0-9]");
                flag =  Regex.IsMatch(strIn, "[a-zA-Z0-9]");
                if(flag)
                {
                    for(int i = 0; i<=strIn.Trim().Length-1;i++)
                    {
                        str = strIn.Substring(i, 1);
                        if (str.Trim().Length == 0) return false;
                        if(reg.IsMatch(str))
                        {
                            cont++;
                        }
                    }
                    if (cont > 0) return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static String TitleCaseString(String s)
        {
            if (s == null) return s;

            String[] words = s.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length == 0) continue;

                Char firstChar = Char.ToUpper(words[i][0]);
                String rest = "";
                if (words[i].Length > 1)
                {
                    rest = words[i].Substring(1).ToLower();
                }
                words[i] = firstChar + rest;
            }
            return String.Join(" ", words);
        }

        public static String StringToDateParseExact(String DateConvert,String ParseExact,String FormatReturn)
        {
            String date = "";
            try
            {
                // we have no need of the parenthetical, get rid of it
                DateConvert = Regex.Replace(DateConvert, " \\(.*\\)$", "");
                // exact string format ... 'GMT' is literal
                DateTime theDate = DateTime.ParseExact(DateConvert, "ddd MMM dd yyyy HH:mm:ss 'GMT'zzz",
                    System.Globalization.CultureInfo.InvariantCulture);

                date = theDate.ToString(FormatReturn);
            }
            catch (Exception)
            {
                date = DateTime.Now.ToString(FormatReturn);
            }

            return date;
        }

        public static decimal ObjectToDecimal_RoundPlace(object obj,int place)
        {
            try
            {
                decimal value = ((obj == null) || (obj == DBNull.Value)) ? 0.00M : Convert.ToDecimal(obj);
                return Math.Round(value, place);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public static XElement ObjectToXElement(object obj)
        {
            if (obj is IEnumerable<object>)
            {
                var objEnumerable = obj as IEnumerable<object>;
                foreach (var xmlItem in objEnumerable)
                {
                    var type = xmlItem.GetType();
                    var properties = type.GetProperties().Where(pi => pi.GetCustomAttributes(typeof(XmlTransformerAttribute), false).Any());
                    foreach (var propInfo in properties)
                    {
                        var json = DataUtil.ObjectToString(propInfo.GetValue(xmlItem));
                        if (!string.IsNullOrEmpty(json))
                        {
                            XmlNode xml = JsonConvert.DeserializeXmlNode(json);
                            propInfo.SetValue(xmlItem, xml.OuterXml);
                        }
                    }
                    properties = type.GetProperties().Where(pi => pi.GetCustomAttributes(typeof(UppercaseAttribute), false).Any());
                    foreach(var propInfo in properties)
                    {
                        var str = DataUtil.NullStringUpper(propInfo.GetValue(xmlItem));
                        propInfo.SetValue(xmlItem, str);
                    }
                }
            }
            using (var memoryStream = new MemoryStream())
            {
                using (TextWriter streamWriter = new StreamWriter(memoryStream))
                {
                    var xmlSerializer = new XmlSerializer(obj.GetType());
                    xmlSerializer.Serialize(streamWriter, obj);
                    return XElement.Parse(Encoding.UTF8.GetString(memoryStream.ToArray()));
                }
            }
        }

        public static DateTime? ExtractDateTimeFromLine(string line)
        {
            var match = Regex.Match(line, @"\d{2}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}");
            if (match.Success)
            {
                string dateStr = match.Value;
                DateTime transferDateTime;
                if (DateTime.TryParseExact(dateStr, "dd-MM-yy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out transferDateTime))
                {
                    return transferDateTime;
                }
            }
            return null;
        }

        public static string ExtractDescripcion(string line)
        {
            string pattern = @"->\s*([^/]+)";
            Match match = Regex.Match(line, pattern);
            if (match.Success)
            {
                string description = ObjectToStringTryParse(match.Groups[1].Value).ToUpper();
                return description;
            }
            return string.Empty;
        }

        public static string ExtractDescripcionInicial(string line)
        {
            string pattern = @"\/([^\/]+)\s*->";
            Match match = Regex.Match(line, pattern);
            if (match.Success)
            {
                string description = ObjectToStringTryParse(match.Groups[1].Value).ToUpper();
                return description;
            }
            return string.Empty;
        }

        public static string XmlToJson(object obj)
        {
            try
            {
                if ((obj == null) || (obj == DBNull.Value))
                {
                    return string.Empty;
                }

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(Convert.ToString(obj));

                return JsonConvert.SerializeXmlNode(doc);

            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public static T JsonToObject<T>(string obj)
        {
            try
            {
                if (string.IsNullOrEmpty(obj))
                {
                    return default(T);
                }

                return JsonConvert.DeserializeObject<T>(obj);

            }
            catch (Exception)
            {
                return default(T);
            }
        }

        public static string JsonToOuterXml(string obj)
        {
            try
            {
                if (string.IsNullOrEmpty(obj))
                {
                    return "";
                }
                XmlNode xml = JsonConvert.DeserializeXmlNode(obj);
                return xml.OuterXml;
            }
            catch (Exception)
            {
                return "";
            }
        }

        public static int? NumberReturnNull(int obj)
        {
            try
            {
                if (obj == 0)
                {
                    return null;
                }

                return obj;

            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string ObjectToBase64String(object obj)
        {
            try
            {
                return ((obj == null) || (obj == DBNull.Value)) ? string.Empty : Convert.ToBase64String(obj as byte[]);
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public static string ToCustomTitleCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            string[] palabras = input.ToLower().Trim().Split(' ');
            string[] excepciones = new string[] { "de", "la", "el", "y", "en", "del", "los", "las", "un", "una", "of" };

            for (int i = 0; i < palabras.Length; i++)
            {
                if (excepciones.Contains(palabras[i]))
                {
                    continue;
                }
                palabras[i] = textInfo.ToTitleCase(palabras[i]);
            }

            return string.Join(" ", palabras);
        }
    }
}
