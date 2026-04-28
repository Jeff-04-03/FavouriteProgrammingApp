using System;
using System.Windows.Forms;

namespace FavouriteProgrammingApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Favourite Programming Languages";

            // Wire up the button events
            button1.Click += ButtonAdd_Click;
            button2.Click += ButtonRemove_Click;
        }

        // ── ADD BUTTON ─────────────────────────────────────────────
        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            string language = PlaceholderText.Text.Trim();

            // Rule 1: Prevent empty input
            if (string.IsNullOrEmpty(language))
            {
                MessageBox.Show("Please enter a language name.", "Empty Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Rule 2: Prevent duplicates (case-insensitive check)
            string[] lines = textBox1.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                if (line.Trim().Equals(language, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"'{language}' is already in the list.", "Duplicate",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            // All checks passed — add the language
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                textBox1.Text = language;
            }
            else
            {
                textBox1.Text += Environment.NewLine + language;
            }
            PlaceholderText.Clear();
        }

        // ── REMOVE BUTTON ───────────────────────────────────────────
        private void ButtonRemove_Click(object sender, EventArgs e)
        {
            string toRemove = PlaceholderText.Text.Trim();

            if (string.IsNullOrEmpty(toRemove))
            {
                MessageBox.Show("Please enter a language name to remove.", "No Input",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] lines = textBox1.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
            bool found = false;
            string result = "";

            foreach (string line in lines)
            {
                if (line.Trim().Equals(toRemove, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                }
                else
                {
                    if (string.IsNullOrEmpty(result))
                    {
                        result = line;
                    }
                    else
                    {
                        result += Environment.NewLine + line;
                    }
                }
            }

            if (found)
            {
                textBox1.Text = result;
                PlaceholderText.Clear();
                MessageBox.Show($"Removed '{toRemove}'.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"'{toRemove}' not found in the list.", "Not Found",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
