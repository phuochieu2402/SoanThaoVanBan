using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDI_SoanThao
{
    public partial class frm_v2 : Form
    {
        public frm_v2()
        {
            InitializeComponent();
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                rtbVanBan.ForeColor = fontDlg.Color;
                rtbVanBan.Font = fontDlg.Font;
            }
        }


        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {
            cbxFont.Items.Clear();
            foreach (FontFamily fontFamily in new InstalledFontCollection().Families)
            {
                cbxFont.Items.Add(fontFamily.Name);
            }
            cbxFont.SelectedItem = "Tahoma";
        }

        private void toolStripComboBox2_Click(object sender, EventArgs e)
        {
            int[] sizeValues = new int[] { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            cbxSize.ComboBox.DataSource = sizeValues;
            cbxSize.SelectedItem = 14;
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {

            rtbVanBan.Clear();

            rtbVanBan.Font = new Font("Tahoma", 14, FontStyle.Regular);
            rtbVanBan.ForeColor = Color.Black;

            LoadFont();
            LoadSize();
            cbxFont.SelectedItem = "Tahoma";
            cbxSize.SelectedItem = 14;

            currentFilePath = null;

            MessageBox.Show("Đã tạo văn bản mới!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {

            rtbVanBan.Clear();

            rtbVanBan.Font = new Font("Tahoma", 14, FontStyle.Regular);
            rtbVanBan.ForeColor = Color.Black;

            LoadFont();
            LoadSize();
            cbxFont.SelectedItem = "Tahoma";
            cbxSize.SelectedItem = 14;

            currentFilePath = null;

            MessageBox.Show("Đã tạo văn bản mới!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void mởTệpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbVanBan.Clear();

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.CheckPathExists = true;
            openFileDialog.Filter = "Text files (*.txt)|*.txt|RichText files (*.rtf)|*.rtf";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string selectedFileName = openFileDialog.FileName;
                currentFilePath = selectedFileName;

                try
                {
                    if (Path.GetExtension(selectedFileName).Equals(".txt", StringComparison.OrdinalIgnoreCase))
                    {
                        rtbVanBan.LoadFile(selectedFileName, RichTextBoxStreamType.PlainText);
                    }
                    else
                    {
                        rtbVanBan.LoadFile(selectedFileName, RichTextBoxStreamType.RichText);
                    }

                    MessageBox.Show("Tập tin đã được mở thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi khi mở tập tin: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                FontStyle style = rtbVanBan.SelectionFont.Style;

                if (rtbVanBan.SelectionFont.Bold)
                {
                    style &= ~FontStyle.Bold;   // bỏ Bold
                }
                else
                {
                    style |= FontStyle.Bold;    // thêm Bold
                }

                rtbVanBan.SelectionFont = new Font(rtbVanBan.SelectionFont, style);
            }
        }
        private void LoadFont()
        {
            cbxFont.Items.Clear();
            foreach (FontFamily fontFamily in new InstalledFontCollection().Families)
            {
                cbxFont.Items.Add(fontFamily.Name);
            }
            cbxFont.SelectedItem = "Tahoma";
        }

        private void LoadSize()
        {
            int[] sizeValues = new int[]
            { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

            cbxSize.ComboBox.DataSource = sizeValues;
            cbxSize.SelectedItem = 14;
        }

        private void adad(object sender, EventArgs e)
        {

        }
        private string currentFilePath = null;

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                saveDialog.Title = "Lưu văn bản";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        rtbVanBan.SaveFile(saveDialog.FileName, RichTextBoxStreamType.RichText);
                        currentFilePath = saveDialog.FileName; // Lưu đường dẫn vào biến toàn cục

                        MessageBox.Show("Lưu tập tin thành công!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                try
                {
                    if (Path.GetExtension(currentFilePath).Equals(".rtf", StringComparison.OrdinalIgnoreCase))
                    {
                        rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    }

                    MessageBox.Show("Lưu tập tin thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Rich Text Format (*.rtf)|*.rtf";
                saveDialog.Title = "Lưu văn bản";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        rtbVanBan.SaveFile(saveDialog.FileName, RichTextBoxStreamType.RichText);
                        currentFilePath = saveDialog.FileName; // Lưu đường dẫn vào biến toàn cục

                        MessageBox.Show("Lưu tập tin thành công!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                try
                {
                    if (Path.GetExtension(currentFilePath).Equals(".rtf", StringComparison.OrdinalIgnoreCase))
                    {
                        rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        rtbVanBan.SaveFile(currentFilePath, RichTextBoxStreamType.PlainText);
                    }

                    MessageBox.Show("Lưu tập tin thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu tập tin: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ToggleStyle(FontStyle style)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                Font currentFont = rtbVanBan.SelectionFont;
                FontStyle newStyle;

                if (currentFont.Style.HasFlag(style))
                    newStyle = currentFont.Style & ~style;
                else
                    newStyle = currentFont.Style | style;

                rtbVanBan.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }

        private void cbxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                string fontName = cbxFont.SelectedItem.ToString();
                float fontSize = rtbVanBan.SelectionFont.Size;
                FontStyle style = rtbVanBan.SelectionFont.Style;

                rtbVanBan.SelectionFont = new Font(fontName, fontSize, style);
            }
        }

        private void cbxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rtbVanBan.SelectionFont != null)
            {
                float fontSize = float.Parse(cbxSize.SelectedItem.ToString());
                string fontName = rtbVanBan.SelectionFont.FontFamily.Name;
                FontStyle style = rtbVanBan.SelectionFont.Style;

                rtbVanBan.SelectionFont = new Font(fontName, fontSize, style);
            }
        }

        private void rtbVanBan_TextChanged(object sender, EventArgs e)
        {
            string text = rtbVanBan.Text.Trim();

            if (string.IsNullOrEmpty(text))
            {
                lbl_Count.Text = "Tổng số từ: 0";
            }
            else
            {
                // StringSplitOptions.RemoveEmptyEntries giúp không đếm các khoảng trắng thừa liên tiếp
                string[] words = text.Split(new char[] { ' ', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                // 4. Cập nhật lên StatusStrip
                lbl_Count.Text = "Tổng số từ: " + words.Length.ToString();
            }
        }

        private void toolStripProgressBar1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFont();
            LoadSize();
            try
            {
                cbxFont.SelectedItem = "Tahoma";
                cbxSize.SelectedItem = 14;
                rtbVanBan.Font = new Font("Tahoma", 14);
            }
            catch { }
        }
        private void thoátToolStripMenuItem_Click(object sender, EventArgs e) //Thoát chương trình
        {
            Application.Exit();
        }
    }
}
