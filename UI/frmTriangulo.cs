using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using EstructuraDeDatos.Models;

namespace EstructuraDeDatos.UI
{
    public class frmTriangulo : Form
    {
        private Label lblLadoA = null!;
        private Label lblLadoB = null!;
        private Label lblLadoC = null!;
        private Label lblBase = null!;
        private Label lblAltura = null!;
        private TextBox txtLadoA = null!;
        private TextBox txtLadoB = null!;
        private TextBox txtLadoC = null!;
        private TextBox txtBase = null!;
        private TextBox txtAltura = null!;
        private Button btnCalcular = null!;
        private Label lblArea = null!;
        private Label lblPerimetro = null!;
        private PictureBox picFigura = null!;
        private ErrorProvider errorProvider = new ErrorProvider();

        public frmTriangulo()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Triángulo";
            Name = "frmTriangulo";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            ClientSize = new Size(520, 300);

            int xLabel = 30, xInput = 120, y = 26, gap = 36;

            lblLadoA = new Label { Name = "lblLadoA", Text = "Lado A:", AutoSize = true, Location = new Point(xLabel, y) };
            txtLadoA = new TextBox { Name = "txtLadoA", Width = 120, Location = new Point(xInput, y - 4) };
                txtLadoA.KeyPress += TxtLadoA_KeyPress;
            y += gap;
            lblLadoB = new Label { Name = "lblLadoB", Text = "Lado B:", AutoSize = true, Location = new Point(xLabel, y) };
            txtLadoB = new TextBox { Name = "txtLadoB", Width = 120, Location = new Point(xInput, y - 4) };
                txtLadoB.KeyPress += TxtLadoB_KeyPress;
            y += gap;
            lblLadoC = new Label { Name = "lblLadoC", Text = "Lado C:", AutoSize = true, Location = new Point(xLabel, y) };
            txtLadoC = new TextBox { Name = "txtLadoC", Width = 120, Location = new Point(xInput, y - 4) };
                txtLadoC.KeyPress += TxtLadoC_KeyPress;
            y += gap;
            lblBase = new Label { Name = "lblBase", Text = "Base:", AutoSize = true, Location = new Point(xLabel, y) };
            txtBase = new TextBox { Name = "txtBase", Width = 120, Location = new Point(xInput, y - 4) };
                txtBase.KeyPress += TxtBase_KeyPress;
            y += gap;
            lblAltura = new Label { Name = "lblAltura", Text = "Altura:", AutoSize = true, Location = new Point(xLabel, y) };
            txtAltura = new TextBox { Name = "txtAltura", Width = 120, Location = new Point(xInput, y - 4) };
                txtAltura.KeyPress += TxtAltura_KeyPress;

            btnCalcular = new Button { Name = "btnCalcular", Text = "Calcular", Size = new Size(100, 34), Location = new Point(xInput, y + 30) };
            btnCalcular.Click += BtnCalcular_Click;

            lblArea = new Label { Name = "lblArea", Text = "Área: -", AutoSize = true, Location = new Point(30, 230) };
            lblPerimetro = new Label { Name = "lblPerimetro", Text = "Perímetro: -", AutoSize = true, Location = new Point(30, 260) };

            picFigura = new PictureBox { Name = "picFigura", SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(360, 26), Size = new Size(130, 130) };

            Controls.AddRange(new Control[] { lblLadoA, txtLadoA, lblLadoB, txtLadoB, lblLadoC, txtLadoC, lblBase, txtBase, lblAltura, txtAltura, btnCalcular, lblArea, lblPerimetro, picFigura });
        }

        private void BtnCalcular_Click(object? sender, EventArgs e)
        {
            try
            {
                var culture = CultureInfo.CurrentCulture;
                if (!decimal.TryParse(txtLadoA.Text, NumberStyles.Number, culture, out var ladoA) ||
                    !decimal.TryParse(txtLadoB.Text, NumberStyles.Number, culture, out var ladoB) ||
                    !decimal.TryParse(txtLadoC.Text, NumberStyles.Number, culture, out var ladoC) ||
                    !decimal.TryParse(txtBase.Text, NumberStyles.Number, culture, out var baseVal) ||
                    !decimal.TryParse(txtAltura.Text, NumberStyles.Number, culture, out var altura))
                {
                        MessageBox.Show(this, "Introducir sólo valores numéricos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                var tri = new Triangulo(ladoA, ladoB, ladoC, baseVal, altura);
                lblArea.Text = $"Área: {tri.CalcularArea():N2}";
                lblPerimetro.Text = $"Perímetro: {tri.CalcularPerimetro():N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void TxtLadoA_KeyPress(object? sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider.SetError(txtLadoA, "Introducir sólo valores numéricos.");
                }
                else
                {
                    errorProvider.SetError(txtLadoA, "");
                }
            }
            private void TxtLadoB_KeyPress(object? sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider.SetError(txtLadoB, "Introducir sólo valores numéricos.");
                }
                else
                {
                    errorProvider.SetError(txtLadoB, "");
                }
            }
            private void TxtLadoC_KeyPress(object? sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                {
                    e.Handled = true;
                    errorProvider.SetError(txtLadoC, "Introducir sólo valores numéricos.");
                }
                else
                {
                    errorProvider.SetError(txtLadoC, "");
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


