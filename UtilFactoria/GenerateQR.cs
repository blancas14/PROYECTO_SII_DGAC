using MessagingToolkit.QRCode.Codec;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria
{
    public class GenerateQR
    {
        public static string DownloadQR(string EncryptText)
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
                ImageToBase64 = null;
            }

            return ImageToBase64;
        }
        
    }
}
