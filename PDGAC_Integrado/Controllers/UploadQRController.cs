using MessagingToolkit.QRCode.Codec;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class UploadQRController : Controller
    {
        //
        // GET: /UploadQR/

        public string DownloadQR(string EncryptText)
        {
            string ImageToBase64 = "";
            try
            {
                QRCodeEncoder encoder = new QRCodeEncoder();
                Bitmap img = encoder.Encode(EncryptText.Trim());
                Image QR = img;
                using (MemoryStream ms = new MemoryStream())
                {
                    QR.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] ImageBytes = ms.ToArray();
                    ImageToBase64 = Convert.ToBase64String(ImageBytes);
                }
            }
            catch (Exception)
            {
                ImageToBase64 = System.Web.Configuration.WebConfigurationManager.AppSettings["no_foto"];
            }

            return ImageToBase64;
        }

        public ActionResult DownloadImgQR(string EncryptText)
        {

            byte[] ImageBytes = null;

            try
            {
                QRCodeEncoder encoder = new QRCodeEncoder();
                Bitmap img = encoder.Encode(EncryptText.Trim());
                Image QR = img;
                using (MemoryStream ms = new MemoryStream())
                {
                    QR.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

                    ImageBytes = ms.ToArray();

                    //ImageToBase64 = Convert.ToBase64String(ImageBytes);
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
                //ImageToBase64 = System.Web.Configuration.WebConfigurationManager.AppSettings["no_foto"];
            }

            return File(ImageBytes,"image/jpeg");

            
        }

    }
}
