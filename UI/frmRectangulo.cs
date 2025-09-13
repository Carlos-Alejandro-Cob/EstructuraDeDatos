using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EstructuraDeDatos.Models;

namespace EstructuraDeDatos.UI
{
    public class frmRectangulo : Form
    {
        private Label lblBase = null!;
        private Label lblAltura = null!;
        private TextBox txtBase = null!;
        private TextBox txtAltura = null!;
        private Button btnCalcular = null!;
        private Label lblArea = null!;
        private Label lblPerimetro = null!;
        private PictureBox picFigura = null!;
        private ErrorProvider errorProvider = new ErrorProvider();

        public frmRectangulo()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Rectángulo";
            Name = "frmRectangulo";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            ClientSize = new Size(420, 260);

            lblBase = new Label { Name = "lblBase", Text = "Base:", AutoSize = true, Location = new Point(30, 30) };
            txtBase = new TextBox { Name = "txtBase", Width = 120, Location = new Point(120, 26) };
                txtBase.KeyPress += TxtBase_KeyPress;
            lblAltura = new Label { Name = "lblAltura", Text = "Altura:", AutoSize = true, Location = new Point(30, 70) };
            txtAltura = new TextBox { Name = "txtAltura", Width = 120, Location = new Point(120, 66) };
                txtAltura.KeyPress += TxtAltura_KeyPress;

            btnCalcular = new Button { Name = "btnCalcular", Text = "Calcular", Size = new Size(100, 34), Location = new Point(120, 110) };
            btnCalcular.Click += BtnCalcular_Click;

            lblArea = new Label { Name = "lblArea", Text = "Área: -", AutoSize = true, Location = new Point(30, 170) };
            lblPerimetro = new Label { Name = "lblPerimetro", Text = "Perímetro: -", AutoSize = true, Location = new Point(30, 200) };

            picFigura = new PictureBox { Name = "picFigura", SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(280, 26), Size = new Size(110, 110) };

            Controls.AddRange(new Control[] { lblBase, txtBase, lblAltura, txtAltura, btnCalcular, lblArea, lblPerimetro, picFigura });
        }

        private void BtnCalcular_Click(object? sender, EventArgs e)
        {
            try
            {
                var culture = CultureInfo.CurrentCulture;
                if (!decimal.TryParse(txtBase.Text, NumberStyles.Number, culture, out var baseVal) ||
                    !decimal.TryParse(txtAltura.Text, NumberStyles.Number, culture, out var alturaVal))
                {
                        MessageBox.Show(this, "Introducir sólo valores numéricos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                var rect = new Rectangulo(baseVal, alturaVal);
                lblArea.Text = $"Área: {rect.CalcularArea():N2}";
                lblPerimetro.Text = $"Perímetro: {rect.CalcularPerimetro():N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void TxtBase_KeyPress(object? sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider.SetError(txtBase, "Introducir sólo valores numéricos.");
                }
                else
                {
                    errorProvider.SetError(txtBase, "");
                }
            }

            private void TxtAltura_KeyPress(object? sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider.SetError(txtAltura, "Introducir sólo valores numéricos.");
                }
                else
                {
                    errorProvider.SetError(txtAltura, "");
                }
            }
    }
}


