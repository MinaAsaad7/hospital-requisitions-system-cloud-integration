using Azure.Storage.Blobs;
using Microsoft.VisualBasic.ApplicationServices;
using PdfSharp.Charting;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;





namespace Requisitions
{
    public partial class Form1 : Form
    {

        List<medItem> Request = new List<medItem>();

        List<medItem>  items  = new List<medItem>();


        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
          string sqlconnection = ConfigurationManager.ConnectionStrings["SqlConnection"].ConnectionString;
            items = LoadMedItems(sqlconnection);

            loadlist();
            
            listView1.Columns.Add("Name", 250);
            listView1.Columns.Add("Qty", 50);

            for (int i = 1; i <= 100; i++)
            {
                comboBox1.Items.Add(i);
            }
        }


        private async void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (listBox1.SelectedItem != null)
            {
                
                label9.Visible = false;
                label10.Visible = false;

                medItem? curr = null;

                foreach (var item in items)
                {
                    if (item.name == listBox1.SelectedItem.ToString())
                    {
                        curr = item;
                        break;
                    }
                }

                richTextBox1.Text = $"Item Number: {curr.num}\n\n" + curr.desc;

                

                pictureBox1.Image = null;
                pictureBox2.Image = null;

                pictureBox1.Enabled = false;
                pictureBox2.Enabled = false;

                ////////////////////////////////////////////////////////
                Image img2 = await getImagefromcloud(ConfigurationManager.AppSettings["BlobBaseUrlStart"] + curr.pic2 + ConfigurationManager.AppSettings["BlobBaseUrlEnd"]);
                Image img = await getImagefromcloud(ConfigurationManager.AppSettings["BlobBaseUrlStart"] + curr.pic1 + ConfigurationManager.AppSettings["BlobBaseUrlEnd"]);

                img = fixImage(img);
                img2 = fixImage(img2);
                pictureBox1.Image = img;
                pictureBox2.Image = img2;

                pictureBox1.Enabled = true;
                pictureBox2.Enabled = true;

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {

                int index = listBox1.SelectedIndex;
                var curr = items[index];

                System.Diagnostics.Process.Start(new ProcessStartInfo
                {
                    FileName = curr.pic1,
                    UseShellExecute = true
                });
            }

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (pictureBox2.Image != null)
            {
                int index = listBox1.SelectedIndex;
                var curr = items[index];

                System.Diagnostics.Process.Start(new ProcessStartInfo
                {
                    FileName = curr.pic2,
                    UseShellExecute = true
                });
            }
        }

        Image fixImage(Image img)
        {
            foreach (var prop in img.PropertyItems)
            {
                if (prop.Id == 0x0112) 
                {
                    int orientationValue = img.GetPropertyItem(0x0112).Value[0];
                    RotateFlipType rotateFlipType = RotateFlipType.RotateNoneFlipNone;

                    switch (orientationValue)
                    {
                        case 1: rotateFlipType = RotateFlipType.RotateNoneFlipNone; break;
                        case 3: rotateFlipType = RotateFlipType.Rotate180FlipNone; break;
                        case 6: rotateFlipType = RotateFlipType.Rotate90FlipNone; break;
                        case 8: rotateFlipType = RotateFlipType.Rotate270FlipNone; break;
                    }

                    img.RotateFlip(rotateFlipType);
                    break;
                }
            }
            return img;
        }

        
        async Task<Image> getImagefromcloud(string url)
        {
          
            byte[] imageBytes = await new HttpClient().GetByteArrayAsync(url);
            return Image.FromStream(new MemoryStream(imageBytes));

        }

        
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select an item from the list.");
                return;
            }
            else
            {
                int flag = 0;

                medItem? curr = null;

                foreach (var item in items)
                {
                    if (item.name == listBox1.SelectedItem.ToString())
                    {
                        curr = item;
                        break;
                    }
                }


                curr.qty = comboBox1.SelectedItem == null ? 0 : int.Parse(comboBox1.SelectedItem.ToString());

                for (int i = 0; i < Request.Count; i++)
                {
                    if (curr.num == Request[i].num)
                    {
                        Request[i].qty += curr.qty;
                        flag = 1;
                        break;
                    }
                }

                if (flag != 1)
                {
                    Request.Add(curr);
                }

                listView1.Items.Clear(); 

                foreach (var recItem in Request)
                {
                    ListViewItem listViewItem = new ListViewItem(recItem.name);
                    listViewItem.SubItems.Add(recItem.qty.ToString());
                    listView1.Items.Add(listViewItem);
                }

                flag = 0;
                comboBox1.SelectedItem = null;
                button2.Enabled = false;

            }

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
        }


        private void button3_Click(object sender, EventArgs e)
        {
            PdfDocument doc = new PdfDocument();
            doc.Info.Title = "Medical Request Sheet";
            string dateTime = DateTime.Now.ToString("yyyy-MM-dd hh:mm tt");
            string floor = comboBox2.SelectedItem.ToString();
            string nurse = textBox2.Text;

            PdfPage page = doc.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(page);
            XFont titleFont = new XFont("Arial", 16, XFontStyleEx.Bold);
            XFont bodyFont = new XFont("Arial", 12, XFontStyleEx.Regular);

            int yPoint = 90;

            gfx.DrawString("Medical Request List", titleFont, XBrushes.Black,
                new XRect(0, yPoint, page.Width, 20), XStringFormats.Center);

            gfx.DrawString($"Floor: {floor}", titleFont, XBrushes.Black, new XRect(10, 20, 200, 20), XStringFormats.TopLeft);
            gfx.DrawString($"Signed by: {nurse}", titleFont, XBrushes.Black, new XRect(10, 45, 200, 20), XStringFormats.TopLeft);

            gfx.DrawString($"{dateTime}", titleFont, XBrushes.Black, new XRect(420, 20, 200, 20), XStringFormats.TopLeft);


            yPoint += 60;

            gfx.DrawString("Item Name", titleFont, XBrushes.Black, new XRect(20, yPoint, 200, 20), XStringFormats.TopLeft);
            gfx.DrawString("Item Number", titleFont, XBrushes.Black, new XRect(200, yPoint, 100, 20), XStringFormats.TopLeft);
            gfx.DrawString("Quantity", titleFont, XBrushes.Black, new XRect(355, yPoint, 100, 20), XStringFormats.TopLeft);
            gfx.DrawString("Position", titleFont, XBrushes.Black, new XRect(485, yPoint, 100, 20), XStringFormats.TopLeft);
            yPoint += 30;

            foreach (var item in Request)
            {
                gfx.DrawString(item.name, bodyFont, XBrushes.Black, new XRect(20, yPoint, 200, 20), XStringFormats.CenterLeft);
                gfx.DrawString(item.num.ToString(), bodyFont, XBrushes.Black, new XRect(200, yPoint, 100, 20), XStringFormats.Center);
                gfx.DrawString(item.qty.ToString(), bodyFont, XBrushes.Black, new XRect(355, yPoint, 50, 20), XStringFormats.Center);
                gfx.DrawString(item.pos.ToString(), bodyFont, XBrushes.Black, new XRect(485, yPoint, 100, 20), XStringFormats.CenterLeft);

                yPoint += 25;

                if (yPoint > page.Height - 50)
                {
                    page = doc.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    yPoint = 40;
                }
            }

            string filename = "MedicalRequest.pdf";
            doc.Save(filename);

            Process.Start(new ProcessStartInfo(filename) { UseShellExecute = true });

            button3.Enabled = false;
            Request.Clear();
            listView1.Items.Clear();
            comboBox2.SelectedItem = null;
            textBox2.Clear();

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            button3.Enabled = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            button2.Enabled = true;
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            string text = textBox1.Text;
            foreach (medItem item in items)
            {
                if (item.name.ToLower().Contains(text.ToLower()) || item.desc.ToLower().Contains(text.ToLower()))
                {
                    listBox1.Items.Add(item.name);
                }
            }

            if (textBox1.Text == "")
            {
                loadlist();
            }
        }

        public void loadlist()
        {
            listBox1.Items.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                listBox1.Items.Add(items[i].name);
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            button5.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {

            if (listView1.SelectedItems.Count != 0)
            {
                var selectedItem = listView1.SelectedItems[0];
                var result = MessageBox.Show($"Are you sure you want to delete {selectedItem.Text} ?"
                , "Deleting an item"
                , MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    foreach (var item in Request)
                    {
                        if (item.name == selectedItem.Text)
                        {
                            Request.Remove(item);
                            break;
                        }
                    }

                    listView1.Items.Remove(selectedItem);
                }

            }

            else
            {
                MessageBox.Show("Please select an item from the list to delete.");
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["BlobConnection"].ConnectionString;
            string containerName = "medpics";
            string folderPath = @"medpics";

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);


            string[] imageFiles = Directory.GetFiles(folderPath);

            foreach (string filePath in imageFiles)
            {
                string blobName = Path.GetFileName(filePath);
                using FileStream stream = System.IO.File.OpenRead(filePath);
                containerClient.UploadBlob(blobName, stream);
                stream.Close();
            }
        }

        private void listBox2_SelectedIndexChanged_2(object sender, EventArgs e)
        {

        }
        public List<medItem> LoadMedItems(string connectionString)
        {
            List<medItem> items = new List<medItem>();

            string query = "SELECT num, name, pos, [desc], pic1, pic2 FROM MedItems";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        medItem item = new medItem(
                            reader.GetString(reader.GetOrdinal("name")),
                            reader.GetInt32(reader.GetOrdinal("num")),
                            reader.GetString(reader.GetOrdinal("pos")),
                            reader.GetString(reader.GetOrdinal("desc")),
                            reader.GetString(reader.GetOrdinal("pic1")),
                            reader.GetString(reader.GetOrdinal("pic2"))
                            );
                        items.Add(item);
                    }
                }
            }

            return items;
        }

    }



    public class medItem
    {
        public string name { get; set;}
        public int num { get; set; }
        public string pos { get; set;}
        public string desc { get; set; }
        public string pic1 { get; set; }
        public string pic2 { get; set; }
        public int qty {  get; set; }

        public medItem(string name, int num, string pos, string desc, string pic1, string pic2)
        {
            this.name = name;
            this.num = num;
            this.pos = pos;
            this.desc = desc;
            this.pic1 = pic1;
            this.pic2 = pic2;
        }

        public medItem(string name, int num, string pos,int qty = 0)
        {
            this.name = name;
            this.num = num;
            this.pos = pos;
            this.qty = qty;
        }

        public override string ToString()
        {
            return $"{name}";
        }
    }

}
