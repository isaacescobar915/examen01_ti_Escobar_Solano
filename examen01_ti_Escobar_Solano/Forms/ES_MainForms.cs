using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace examen01_ti_Escobar_Solano.Forms
{
    public partial class ES_MainForms: Form
    {
        private ICalculator_ES _sumCalculator_ES;
        private ICalculator_ES _subCalculator_ES;

        // Controles
        private TextBox txtNumberA_ES;
        private TextBox txtNumberB_ES;
        private Button btnSumar_ES;
        private Button btnRestar_ES;
        private Label lblResult_ES;

        public MainForm_ES()
            {
            InitializeComponent_ES();

            _sumCalculator_ES = new AdditionCalculator_ES();
            _subCalculator_ES = new SubtractionCalculator_ES();
        }
        private void InitializeComponent_ES()
        {
            this.txtNumberA_ES = new TextBox() { Left = 20, Top = 20, Width = 400 };
            this.txtNumberB_ES = new TextBox() { Left = 20, Top = 60, Width = 400 };
            this.btnSumar_ES = new Button() { Left = 20, Top = 100, Text = "SUMAR", Width = 180 };
            this.btnRestar_ES = new Button() { Left = 240, Top = 100, Text = "RESTAR", Width = 180 };
            this.lblResult_ES = new Label() { Left = 20, Top = 150, Width = 400, Height = 30 };

            this.btnSumar_ES.Click += new EventHandler(btnSumar_ES_Click);
            this.btnRestar_ES.Click += new EventHandler(btnRestar_ES_Click);

            this.Controls.Add(txtNumberA_ES);
            this.Controls.Add(txtNumberB_ES);
            this.Controls.Add(btnSumar_ES);
            this.Controls.Add(btnRestar_ES);
            this.Controls.Add(lblResult_ES);

            this.Text = "Calculadora ES";
            this.Width = 460;
            this.Height = 250;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnSumar_ES_Click(object sender, EventArgs e)
        {
            string result_ES = _sumCalculator_ES.Calculate_ES(txtNumberA_ES.Text, txtNumberB_ES.Text);
            lblResult_ES.Text = "SUMA: " + result_ES;
        }

        private void btnRestar_ES_Click(object sender, EventArgs e)
        {
            string result_ES = _subCalculator_ES.Calculate_ES(txtNumberA_ES.Text, txtNumberB_ES.Text);
            lblResult_ES.Text = "RESTA: " + result_ES;
        }
    }
}
    