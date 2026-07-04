using System.IO;
using System.Net.Mail;

namespace note_app
{
    public partial class Form1 : Form
    {
        string file = Path.Combine(Application.StartupPath, "notes.txt");
        public Form1()
        {
            InitializeComponent();
            titles();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string title = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Set the note title.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show("Please fill in the text field. Text cannot be empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            title = title.Replace("|", "-");
            string content = richTextBox1.Text.Replace(Environment.NewLine, " ").Replace("\n", " ").Replace("\r", " ");
            string newtext = title + " | " + content + Environment.NewLine;
            try
            {
                File.AppendAllText(file, newtext);
                richTextBox1.Text = "";
                textBox1.Text = "";
                titles();
                MessageBox.Show("Text saved successfully.", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error)
            {
                MessageBox.Show("Error: " + error.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // listBox1.Items.Add(title);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            richTextBox1.Text = "";
            textBox1.Text = "";
        }

        private void titles()
        {
            listBox1.Items.Clear();
            if (!File.Exists(file)) return;
            string[] notes = File.ReadAllLines(file);
            foreach (string note in notes)
            {
                if (note.Contains(" | "))
                {
                    string[] a = note.Split(new string[] { " | " }, StringSplitOptions.None);
                    string title2 = a[0];
                    listBox1.Items.Add(title2);
                }

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a note from the list to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string selected = listBox1.SelectedItem.ToString();
            DialogResult res = MessageBox.Show($"Are you sure you want to delete: {selected}", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                string[] x = File.ReadAllLines(file);
                System.Collections.Generic.List<string> newnotes = new System.Collections.Generic.List<string>();
                foreach (string newnote in x)
                {
                    if (newnote.Contains(" | "))
                    {
                        string[] y = newnote.Split(new string[] { " | " }, StringSplitOptions.None);
                        if (y[0] != selected)
                        {
                            newnotes.Add(newnote);
                        }

                    }
                }
                File.WriteAllLines(file, newnotes);
                textBox1.Text = "";
                richTextBox1.Text = "";
                titles();
                MessageBox.Show("Note deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;
            string selected = listBox1.SelectedItem.ToString();
            string[] lines = File.ReadAllLines(file);
            foreach(string line in lines) {
               if(line.Contains(" | "))
                {
                    string[] str = line.Split(new string[] { " | " }, StringSplitOptions.None);
                    if (str[0] == selected)
                    {
                        textBox1.Text = str[0];
                        richTextBox1.Text = str[1];
                        break;
                    }
                }
            }

        }
    }
}