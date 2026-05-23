using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace steganografia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        byte[] data;
        Bitmap mainImage;
        Bitmap EncryptedImage;
        OpenFileDialog ofd = new OpenFileDialog();
        string[] type = new string[3];

        private byte getByte(byte[] bits)
        {
            String bitString = "";
            for (int i = 0; i < 8; i++)
                bitString += bits[i];
            byte newpix = Convert.ToByte(bitString, 2);
            int dePix = (int)newpix;
            return (byte)dePix;
        }

        private byte[] getStringBits(string data)
        {
            byte[] text = System.Text.Encoding.UTF8.GetBytes(data);
            BitArray bits = new BitArray(text);
            bool[] boolarray = new bool[bits.Count];
            bits.CopyTo(boolarray, 0);
            byte[] bitsArray = boolarray.Select(bit => (byte)(bit ? 1 : 0)).ToArray();
            Array.Reverse(bitsArray);
            return bitsArray;
        }

        private byte[] getBits(byte simplepixel)
        {
            int pixel = 0;
            pixel = (int)simplepixel;
            BitArray bits = new BitArray(new byte[] { (byte)pixel });
            bool[] boolarray = new bool[bits.Count];
            bits.CopyTo(boolarray, 0);
            byte[] bitsArray = boolarray.Select(bit => (byte)(bit ? 1 : 0)).ToArray();
            Array.Reverse(bitsArray);
            return bitsArray;
        }

        public void binRead()
        {
            DialogResult orb = openFileDialog1.ShowDialog();

            if (orb == DialogResult.OK)
            {
                string path = openFileDialog1.FileName;

                try
                {
                    using (FileStream fs = File.Open(path, FileMode.Open))
                    {
                        data = new BinaryReader(fs).ReadBytes((int)fs.Length);
                    }
                }
                catch (IOException ioe)
                {
                    MessageBox.Show("Error while opening file!" + ioe.Message);
                }
            }
        }

        public Color embed(Color pixel, byte[] bits)
        {

            byte[] RedBits = getBits((byte)pixel.R);
            byte[] GreenBits = getBits((byte)pixel.G);
            byte[] BlueBits = getBits((byte)pixel.B);

            #region BitChange
            RedBits[5] = bits[0];
            GreenBits[5] = bits[1];
            RedBits[6] = bits[2];
            RedBits[7] = bits[3];
            GreenBits[6] = bits[4];
            GreenBits[7] = bits[5];
            BlueBits[6] = bits[6];
            BlueBits[7] = bits[7];

            byte newRed = getByte(RedBits);
            byte newGreen = getByte(GreenBits);
            byte newBlue = getByte(BlueBits);

            return Color.FromArgb(newRed, newGreen, newBlue);

        }

        public byte extract(Color pixel)
        {
            byte[] RedBits = getBits((byte)pixel.R);
            byte[] GreenBits = getBits((byte)pixel.G);
            byte[] BlueBits = getBits((byte)pixel.B);
            byte[] BitsToDecrypt = new byte[8];

            BitsToDecrypt[0] = RedBits[5];
            BitsToDecrypt[1] = GreenBits[5];
            BitsToDecrypt[2] = RedBits[6];
            BitsToDecrypt[3] = RedBits[7];
            BitsToDecrypt[4] = GreenBits[6];
            BitsToDecrypt[5] = GreenBits[7];
            BitsToDecrypt[6] = BlueBits[6];
            BitsToDecrypt[7] = BlueBits[7];

            return getByte(BitsToDecrypt);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBoxMainImage.ImageLocation = ofd.FileName;
                pictureBoxMainImage.Text = ofd.FileName;
                pictureBoxMainImage.SizeMode = PictureBoxSizeMode.StretchImage;
                Bitmap img = new Bitmap(ofd.FileName);
                btnEmbed.Enabled = true;
                labelSukces.Visible = false;
            }
        }

        private void btnEmbed_Click(object sender, EventArgs e)
        {
            string textbox = txtMessage.Text;
            char[] textarray = txtMessage.Text.ToArray();

            mainImage = new Bitmap(pictureBoxMainImage.Image);

            #region Encoding

            #region type_embed

            string[] type = new string[] { "t", "t", "1" };

            for (int j = 0; j < 3; j++)
            {
                Color pixel = mainImage.GetPixel(mainImage.Width - j - 1, mainImage.Height - 1);
                pixel = embed(pixel, getStringBits(type[j]));
                mainImage.SetPixel(mainImage.Width - j - 1, mainImage.Height - 1, pixel);
            }

            #endregion


            #region length_embed

            string a = Convert.ToString((txtMessage.Text).Length);
            a = a.PadLeft(13, '0'); 
            char[] b = a.ToArray();

            for (int j = 3; j < 16; j++)
            {
                string aString = Convert.ToString(b[j - 3]);
                Color pixel = mainImage.GetPixel(mainImage.Width - j - 1, mainImage.Height - 1);
                pixel = embed(pixel, getStringBits(aString));
                mainImage.SetPixel(mainImage.Width - j - 1, mainImage.Height - 1, pixel);
            }

            #endregion

            int k = 0;

            for (int i = 0; i < mainImage.Height; i++)
            {
                for (int j = 0; j < mainImage.Width; j++)
                {
                    if (k < textbox.Length)
                    {
                        string msg = Convert.ToString(textarray[i + j]);
                        Color pixel = mainImage.GetPixel(j, i);
                        pixel = embed(pixel, getStringBits(msg));
                        mainImage.SetPixel(j, i, pixel);
                        k++;
                    }

                }
            }

            #endregion
            btnSaveFile.Enabled = true;
            labelSukces.Visible = true;
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveEncoded = new SaveFileDialog();
            saveEncoded.Filter = ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            string pathEncoded = "";

            if (saveEncoded.ShowDialog() == DialogResult.OK)
            {
                pathEncoded = saveEncoded.FileName;
            }

            try
            {
                mainImage.Save(pathEncoded);

                MessageBox.Show("Zapisano obrazek w lokalizacji:\n" + pathEncoded);
            }
            catch (IOException ioe)
            {
                MessageBox.Show("Błąd przy zapisie!" + ioe.Message);
            }
        }

        private void btnBrowseExtract_Click(object sender, EventArgs e)
        {

            ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBoxEncodedFile.ImageLocation = ofd.FileName;
                pictureBoxEncodedFile.Text = ofd.FileName;
                pictureBoxEncodedFile.SizeMode = PictureBoxSizeMode.StretchImage;
                EncryptedImage = new Bitmap(ofd.FileName);
                btnExtract.Enabled = true;
            }
        }

        private void btnExtract_Click(object sender, EventArgs e)
        {
            EncryptedImage = new Bitmap(pictureBoxEncodedFile.Image);
            txtHiddenMessage.Text = "";

            #region Decoding

            int k = 0;
            string tlength = "";

            #region length_extract

            for (int j = 3; j < 16; j++)
            {
                Color pixelToDecode = EncryptedImage.GetPixel(EncryptedImage.Width - j - 1, EncryptedImage.Height - 1);
                byte delength = extract(pixelToDecode);
                tlength += Convert.ToInt32(Encoding.ASCII.GetString(BitConverter.GetBytes(delength)));
            }

            int length = Convert.ToInt32(tlength);

            #endregion

            k = 0;

            for (int i = 0; i < EncryptedImage.Height; i++)
            {
                for (int j = 0; j < EncryptedImage.Width; j++)
                {
                    if (k < length)
                    {
                        Color pixelToDecode = EncryptedImage.GetPixel(j, i);
                        byte demsg = extract(pixelToDecode);
                        txtHiddenMessage.Text += Encoding.ASCII.GetString(BitConverter.GetBytes(demsg));
                        k++;
                    }
                }
            }

            #endregion
        }
    }
}
#endregion