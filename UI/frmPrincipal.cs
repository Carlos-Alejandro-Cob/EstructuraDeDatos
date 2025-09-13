using System;
using System.Drawing;
using System.Windows.Forms;
namespace EstructuraDeDatos.UI
{
    public class frmPrincipal : Form
    {
        private Button btnRectangulo = null!;
        private Button btnCirculo = null!;
        private Button btnCuadrado = null!;
        private Button btnTriangulo = null!;
        private Label lblTitulo = null!;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Calculadora de Áreas y Perímetros";
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            ClientSize = new Size(520, 320);

            lblTitulo = new Label
            {
                Name = "lblTitulo",
                Text = "Seleccione una figura",
                AutoSize = true,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Location = new Point(150, 20)
            };

            btnRectangulo = new Button
            {
                Name = "btnRectangulo",
                Text = "Rectángulo",
                Size = new Size(120, 40),
                Location = new Point(50, 80)
            };
            btnRectangulo.Click += (s, e) => new frmRectangulo().ShowDialog(this);

            btnCirculo = new Button
            {
                Name = "btnCirculo",
                Text = "Círculo",
                Size = new Size(120, 40),
                Location = new Point(200, 80)
            };
            btnCirculo.Click += (s, e) => new frmCirculo().ShowDialog(this);

            btnCuadrado = new Button
            {
                Name = "btnCuadrado",
                Text = "Cuadrado",
                Size = new Size(120, 40),
                Location = new Point(350, 80)
            };
            btnCuadrado.Click += (s, e) => new frmCuadrado().ShowDialog(this);

            btnTriangulo = new Button
            {
                Name = "btnTriangulo",
                Text = "Triángulo",
                Size = new Size(120, 40),
                Location = new Point(200, 140)
            };
            btnTriangulo.Click += (s, e) => new frmTriangulo().ShowDialog(this);

            Controls.Add(lblTitulo);
            Controls.AddRange(new Control[] { btnRectangulo, btnCirculo, btnCuadrado, btnTriangulo });
        }
    }
}


