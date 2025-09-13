using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EstructuraDeDatos.Models;

namespace EstructuraDeDatos.UI
{
    public class frmCirculo : Form
    {
        private Label lblRadio = null!;
        private TextBox txtRadio = null!;
        private Button btnCalcular = null!;
        private Label lblArea = null!;
        private Label lblPerimetro = null!;
        private PictureBox picFigura = null!;
        private ErrorProvider errorProvider = new ErrorProvider();

        public frmCirculo()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Círculo";
            Name = "frmCirculo";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            ClientSize = new Size(420, 220);

            lblRadio = new Label { Name = "lblRadio", Text = "Radio:", AutoSize = true, Location = new Point(30, 30) };
            txtRadio = new TextBox { Name = "txtRadio", Width = 120, Location = new Point(120, 26) };
                txtRadio.KeyPress += TxtRadio_KeyPress;

            btnCalcular = new Button { Name = "btnCalcular", Text = "Calcular", Size = new Size(100, 34), Location = new Point(120, 70) };
            btnCalcular.Click += BtnCalcular_Click;

            lblArea = new Label { Name = "lblArea", Text = "Área: -", AutoSize = true, Location = new Point(30, 130) };
            lblPerimetro = new Label { Name = "lblPerimetro", Text = "Perímetro: -", AutoSize = true, Location = new Point(30, 160) };

            picFigura = new PictureBox { Name = "picFigura", SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(280, 26), Size = new Size(110, 110) };

            Controls.AddRange(new Control[] { lblRadio, txtRadio, btnCalcular, lblArea, lblPerimetro, picFigura });
        }

        private void BtnCalcular_Click(object? sender, EventArgs e)
        {
            try
            {
                var culture = CultureInfo.CurrentCulture;
                if (!decimal.TryParse(txtRadio.Text, NumberStyles.Number, culture, out var radio))
                {
                        MessageBox.Show(this, "Introducir sólo valores numéricos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                var cir = new Circulo(radio);
                lblArea.Text = $"Área: {cir.CalcularArea():N2}";
                lblPerimetro.Text = $"Perímetro: {cir.CalcularPerimetro():N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void TxtRadio_KeyPress(object? sender, KeyPressEventArgs e)
            {
                // Permitir solo dígitos, punto decimal y teclas de control
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider.SetError(txtRadio, "Introducir sólo valores numéricos.");
                }
                else
                {
                    errorProvider.SetError(txtRadio, "");
                }
            }
    }
}


