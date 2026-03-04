using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using ZXing;
using ZXing.Common;
using System.Drawing;
using System.Diagnostics;
using System.Configuration;

namespace Requisitions
{
    public partial class Form2 : Form
    {
        List<medItem> items = new List<medItem>
        {
            new medItem("Tubing Anesthesia",16089600,"L1S4","Common alternative names for anesthesia tubing:\nBreathing circuit\nAnesthesia circuit\nBreathing system tubing\nCorrugated breathing tube","1.jpg","1_2.jpg"),
            new medItem("Tubing Extension Twin Set",16259000,"L3S3","Extension Set, 32 Inch","2.jpg","2_2.jpg"),
            new medItem("Wipe Bleach Sanicloth",54072000,"N2S3","Sani-cloth germicidal disposable wipe\nLarge wipe","3.jpg","3_2.jpg"),
            new medItem("Syringe Insulin 1 ml",30962900,"K2S4","1 ml Insulin syringe\nluer lock with tip cap","4.jpg","4_2.jpg"),
            new medItem("Needle Blunt 18*1",30581000,"K2S3","blunt fill needle 18g x 1 | 1.2mm x 25 mm","5.jpg","5_2.jpg"),
            new medItem("Nitrile Ice Small",52001000,"H1","gloves small","6.jpg","6_2.jpg")
        };

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
             string itemNumber = textBox1.Text;

            string itemName = "";

                foreach (var item in items)
                {
                    if (item.num.ToString() == itemNumber)
                    {
                        itemName = item.name;
                        break;
                    }
                }

                var pdf = new PdfDocument();
                var page = pdf.AddPage();
                page.Width = 600;
                page.Height = 300;
                var gfx = XGraphics.FromPdfPage(page);

                double leftStickerX = 50;
                double rightStickerX = 300;
                double stickerY = 50;

                DrawSticker(gfx, itemNumber, itemName, leftStickerX, stickerY);

                DrawSticker(gfx, itemNumber, itemName, rightStickerX, stickerY);

                pdf.Save("stickers.pdf");
                Console.WriteLine("PDF generated!");
                Process.Start(new ProcessStartInfo("stickers.pdf") { UseShellExecute = true });

        }

        static void DrawSticker(XGraphics gfx, string itemNumber, string itemName, double x, double y)
        {
            var barcodeStream = GenerateBarcode(itemNumber); 
            var barcode = XImage.FromStream(barcodeStream);

            gfx.DrawImage(barcode, x, y, 200, 50);

            var fontNormal = new XFont("Arial", 14, XFontStyleEx.Regular);
            gfx.DrawString(itemName, fontNormal, XBrushes.Black, new XRect(x, y + 52, 200, 20), XStringFormats.TopCenter);


            var fontBold = new XFont("Arial", 14,XFontStyleEx.Bold);
            gfx.DrawString(itemNumber, fontBold, XBrushes.Black, new XRect(x, y + 70, 200, 20), XStringFormats.TopCenter);


            barcode.Dispose();
            barcodeStream.Dispose();
        }

        static MemoryStream GenerateBarcode(string text)
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions
                {
                    Height = 50,
                    Width = 200,
                    Margin = 0
                }
            };

            var pixelData = writer.Write(text);

            var bitmap = new Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height),
                                             System.Drawing.Imaging.ImageLockMode.WriteOnly,
                                             System.Drawing.Imaging.PixelFormat.Format32bppRgb);

            try
            {
                System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }

            var ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Position = 0; 
            return ms;
        }
    }


}
