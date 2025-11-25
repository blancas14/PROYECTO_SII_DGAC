
using MessagingToolkit.QRCode.Codec;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
 

namespace UtilesMVC
{
    public static class Utiles
    {
        public static Dictionary<string, object> GetErrorsFromModelState(ModelStateDictionary modelStateDictionary)
        {
            var errors = new Dictionary<string, object>();
            foreach (var key in modelStateDictionary.Keys)
            {
                // Only send the errors to the client.
                if (!key.ToLowerInvariant().Contains('.'))
                {
                    if (modelStateDictionary[key].Errors.Count > 0)
                    {
                        errors[key] = modelStateDictionary[key].Errors;
                    }
                }
            }

            return errors;
        }

        public static Dictionary<string, object> GetErrorsFromModel(ModelStateDictionary modelState)
        {
            var errors = new Dictionary<string, object>();

            foreach (var key in modelState.Keys)
            {
                var errorMessages = modelState[key].Errors
                                    .Select(e => e.ErrorMessage) // Solo extrae el mensaje
                                    .ToList();

                if (errorMessages.Count > 0)
                {
                    errors[key] = modelState[key].Errors;
                }
            }

            return errors;
        }

        public static bool SaveFileBase(HttpPostedFileBase file, string dirname, out string filename)
        {
            filename = String.Empty;

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var dirName = ConfigurationManager.AppSettings[dirname];

                    var path = Path.Combine(@"\\" + serverName, dirName);

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    filename = Guid.NewGuid() + Path.GetExtension(file.FileName);

                    var fullPath = Path.Combine(path, filename);

                    file.SaveAs(fullPath);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool DeleteFileBase(string filename, string dirname)
        {
            try
            {
                if (!String.IsNullOrEmpty(filename))
                {
                    var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var dirName = ConfigurationManager.AppSettings[dirname];

                    var path = Path.Combine(@"\\" + serverName, dirName, filename);

                    if (File.Exists(path))
                    {
                        File.Delete(path);
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool ReplaceFileBase(HttpPostedFileBase file, string dirname, string basename, out string filename)
        {
            filename = basename;

            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var dirName = ConfigurationManager.AppSettings[dirname];

                    var path = Path.Combine(@"\\" + serverName, dirName);

                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }

                    //filename.OrDefault(Guid.NewGuid() + Path.GetExtension(file.FileName));

                    var fullPath = Path.Combine(path, filename);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }

                    file.SaveAs(fullPath);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool ReadFileBase(string filename, string dirname, out byte[] fileContents, out string contentType)
        {
            fileContents = Array.Empty<byte>();
            contentType = String.Empty;

            try
            {
                if (!String.IsNullOrEmpty(filename))
                {
                    var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
                    var dirName = ConfigurationManager.AppSettings[dirname];

                    var path = Path.Combine(@"\\" + serverName, dirName, filename);

                    if (!System.IO.File.Exists(path))
                    {
                        throw new FileNotFoundException();
                    }

                    fileContents = File.ReadAllBytes(path);
                    contentType = MimeMapping.GetMimeMapping(path);

                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        //public static string IIf(bool expr, string truepart , string falsepart)
        //{
        //    return expr ? truepart : falsepart;
        //}

        public static bool SaveImageQR(string encryptText, string dirname, out string filename)
        {
            filename = String.Empty;

            try
            {
                var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
                var dirName = ConfigurationManager.AppSettings[dirname];

                var path = Path.Combine(@"\\" + serverName, dirName);

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filename = Guid.NewGuid() + ".jpg";

                var fullPath = Path.Combine(path, filename);

                QRCodeEncoder encoder = new QRCodeEncoder();
                Image imageQR = encoder.Encode(encryptText.Trim());
                imageQR.Save(fullPath, ImageFormat.Jpeg);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool SaveImageFromBase64(string base64String, string dirname, out string filename)
        {
            filename = String.Empty;

            try
            {
                var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
                var dirName = ConfigurationManager.AppSettings[dirname];

                var path = Path.Combine(@"\\" + serverName, dirName);

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                filename = Guid.NewGuid() + ".png";

                var fullPath = Path.Combine(path, filename);

                byte[] imageBytes = Convert.FromBase64String(base64String);

                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    Image image = Image.FromStream(ms);
                    image.Save(fullPath);
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
