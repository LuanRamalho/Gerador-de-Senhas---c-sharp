using System;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace PasswordGeneratorApp
{
    public partial class Form1 : Form
    {
        // Componentes da Interface
        private TextBox txtLength;
        private CheckBox chkLower, chkUpper, chkNumbers, chkSpecial;
        private Label lblResult;
        private Button btnGenerate, btnCopy;

        public Form1()
        {
            SetupInterface();
        }

        private void SetupInterface()
        {
            // Configurações da Janela Principal
            this.Text = "Mega Password Generator";
            this.Size = new Size(400, 500);
            this.BackColor = Color.FromArgb(30, 30, 45); // Fundo Escuro Moderno
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Título
            Label lblTitle = new Label {
                Text = "Gerador de Senhas",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 127), // Verde Primavera
                Dock = DockStyle.Top,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Campo de Quantidade
            Label lblInfo = new Label { Text = "Qtd de Caracteres:", ForeColor = Color.White, Location = new Point(50, 80), AutoSize = true };
            txtLength = new TextBox { 
                Location = new Point(200, 77), 
                Width = 50, 
                BackColor = Color.FromArgb(45, 45, 65), 
                ForeColor = Color.Yellow,
                BorderStyle = BorderStyle.FixedSingle,
                Text = "12"
            };

            // Checkboxes Coloridos
            chkLower = CreateStyledCheckBox("Letras Minúsculas (abc)", 120, Color.LightBlue);
            chkUpper = CreateStyledCheckBox("Letras Maiúsculas (ABC)", 155, Color.LightPink);
            chkNumbers = CreateStyledCheckBox("Números (123)", 190, Color.LightYellow);
            chkSpecial = CreateStyledCheckBox("Especiais (!@#)", 225, Color.MediumPurple);

            // Resultado da Senha
            lblResult = new Label {
                Text = "Sua senha aparecerá aqui",
                Location = new Point(20, 270),
                Size = new Size(345, 60),
                BackColor = Color.FromArgb(20, 20, 30),
                ForeColor = Color.Cyan,
                Font = new Font("Consolas", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Botão Gerar
            btnGenerate = new Button {
                Text = "GERAR SENHA",
                Location = new Point(50, 350),
                Size = new Size(285, 45),
                BackColor = Color.FromArgb(128, 0, 255), // Roxo
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.Click += GeneratePassword;

            // Botão Copiar
            btnCopy = new Button {
                Text = "COPIAR",
                Location = new Point(50, 405),
                Size = new Size(285, 35),
                BackColor = Color.FromArgb(60, 60, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCopy.Click += (s, e) => {
                if (!string.IsNullOrEmpty(lblResult.Text)) {
                    Clipboard.SetText(lblResult.Text);
                    MessageBox.Show("Senha copiada para a área de transferência!");
                }
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblInfo, txtLength, chkLower, chkUpper, chkNumbers, chkSpecial, lblResult, btnGenerate, btnCopy });
        }

        private CheckBox CreateStyledCheckBox(string text, int y, Color color)
        {
            return new CheckBox {
                Text = text,
                Location = new Point(50, y),
                ForeColor = color,
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Checked = true
            };
        }

        private void GeneratePassword(object sender, EventArgs e)
        {
            const string lower = "abcdefghijklmnopqrstuvwxyz";
            const string upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string numbers = "0123456789";
            const string special = "!@#$%^&*()_+-=[]{}|;:,.<>?";

            StringBuilder charSet = new StringBuilder();
            if (chkLower.Checked) charSet.Append(lower);
            if (chkUpper.Checked) charSet.Append(upper);
            if (chkNumbers.Checked) charSet.Append(numbers);
            if (chkSpecial.Checked) charSet.Append(special);

            if (charSet.Length == 0) {
                MessageBox.Show("Selecione pelo menos uma opção!");
                return;
            }

            if (int.TryParse(txtLength.Text, out int length) && length > 0) {
                if (length > 100) length = 100; // Limite de segurança visual

                Random random = new Random();
                string password = new string(Enumerable.Repeat(charSet.ToString(), length)
                                .Select(s => s[random.Next(s.Length)]).ToArray());
                
                lblResult.Text = password;
            } else {
                MessageBox.Show("Insira um número válido para o tamanho.");
            }
        }
    }
}