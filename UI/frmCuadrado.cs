using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EstructuraDeDatos.Models;

namespace EstructuraDeDatos.UI
{
    public class frmCuadrado : Form
    {
        private Label lblLado = null!;
        private TextBox txtLado = null!;
        private Button btnCalcular = null!;
        private Label lblArea = null!;
        private Label lblPerimetro = null!;
        private PictureBox picFigura = null!;
        private ErrorProvider errorProvider = new ErrorProvider();

        public frmCuadrado()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Cuadrado";
            Name = "frmCuadrado";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            ClientSize = new Size(420, 220);

            lblLado = new Label { Name = "lblLado", Text = "Lado:", AutoSize = true, Location = new Point(30, 30) };
            txtLado = new TextBox { Name = "txtLado", Width = 120, Location = new Point(120, 26) };
                txtLado.KeyPress += TxtLado_KeyPress;

            btnCalcular = new Button { Name = "btnCalcular", Text = "Calcular", Size = new Size(100, 34), Location = new Point(120, 70) };
            btnCalcular.Click += BtnCalcular_Click;

            lblArea = new Label { Name = "lblArea", Text = "Área: -", AutoSize = true, Location = new Point(30, 130) };
            lblPerimetro = new Label { Name = "lblPerimetro", Text = "Perímetro: -", AutoSize = true, Location = new Point(30, 160) };

            picFigura = new PictureBox { Name = "picFigura", SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(280, 26), Size = new Size(110, 110) };

            Controls.AddRange(new Control[] { lblLado, txtLado, btnCalcular, lblArea, lblPerimetro, picFigura });
        }

        private void BtnCalcular_Click(object? sender, EventArgs e)
        {
            try
            {
                var culture = CultureInfo.CurrentCulture;
                if (!decimal.TryParse(txtLado.Text, NumberStyles.Number, culture, out var lado))
                {
                        MessageBox.Show(this, "Introducir sólo valores numéricos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                var cua = new Cuadrado(lado);
                lblArea.Text = $"Área: {cua.CalcularArea():N2}";
                lblPerimetro.Text = $"Perímetro: {cua.CalcularPerimetro():N2}";

                    // Dibujar cuadrado en PictureBox de 64x64
                    Bitmap bmp = new Bitmap(64, 64);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        // Margen para que se vea bien
                        int margen = 8;
                        int size = 64 - 2 * margen;
                        g.FillRectangle(Brushes.LightBlue, margen, margen, size, size);
                        g.DrawRectangle(Pens.DarkBlue, margen, margen, size, size);
                    }
                    picFigura.Image = bmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void TxtLado_KeyPress(object? sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider.SetError(txtLado, "Introducir sólo valores numéricos.");
                }
                else
                {
                    errorProvider.SetError(txtLado, "");
                }
            }
    }
}


