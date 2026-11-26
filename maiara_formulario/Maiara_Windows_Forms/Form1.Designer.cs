namespace Maiara_Windows_Forms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            Txt_Cpf = new TextBox();
            label2 = new Label();
            Txt_Nome = new TextBox();
            label3 = new Label();
            Txt_Endereco = new TextBox();
            label4 = new Label();
            Txt_Cep = new TextBox();
            label5 = new Label();
            Txt_Cidade = new TextBox();
            label6 = new Label();
            Txt_Estado = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.LightCoral;
            label1.Location = new Point(12, 89);
            label1.Name = "label1";
            label1.Size = new Size(129, 25);
            label1.TabIndex = 0;
            label1.Text = "CPF:";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // Txt_Cpf
            // 
            Txt_Cpf.Location = new Point(161, 91);
            Txt_Cpf.Name = "Txt_Cpf";
            Txt_Cpf.Size = new Size(125, 27);
            Txt_Cpf.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.LightCoral;
            label2.Location = new Point(12, 133);
            label2.Name = "label2";
            label2.Size = new Size(129, 25);
            label2.TabIndex = 2;
            label2.Text = "Nome:";
            label2.TextAlign = ContentAlignment.TopRight;
            // 
            // Txt_Nome
            // 
            Txt_Nome.Location = new Point(161, 137);
            Txt_Nome.Name = "Txt_Nome";
            Txt_Nome.Size = new Size(125, 27);
            Txt_Nome.TabIndex = 3;
            // 
            // label3
            // 
            label3.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.LightCoral;
            label3.Location = new Point(12, 185);
            label3.Name = "label3";
            label3.Size = new Size(129, 25);
            label3.TabIndex = 4;
            label3.Text = "Endereco:";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // Txt_Endereco
            // 
            Txt_Endereco.Location = new Point(161, 183);
            Txt_Endereco.Name = "Txt_Endereco";
            Txt_Endereco.Size = new Size(125, 27);
            Txt_Endereco.TabIndex = 5;
            // 
            // label4
            // 
            label4.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.LightCoral;
            label4.Location = new Point(12, 227);
            label4.Name = "label4";
            label4.Size = new Size(129, 25);
            label4.TabIndex = 6;
            label4.Text = "Cep:";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // Txt_Cep
            // 
            Txt_Cep.Location = new Point(161, 225);
            Txt_Cep.Name = "Txt_Cep";
            Txt_Cep.Size = new Size(125, 27);
            Txt_Cep.TabIndex = 7;
            // 
            // label5
            // 
            label5.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.LightCoral;
            label5.Location = new Point(12, 275);
            label5.Name = "label5";
            label5.Size = new Size(129, 25);
            label5.TabIndex = 8;
            label5.Text = "Cidade:";
            label5.TextAlign = ContentAlignment.TopRight;
            label5.Click += label5_Click;
            // 
            // Txt_Cidade
            // 
            Txt_Cidade.Location = new Point(161, 271);
            Txt_Cidade.Name = "Txt_Cidade";
            Txt_Cidade.Size = new Size(125, 27);
            Txt_Cidade.TabIndex = 9;
            // 
            // label6
            // 
            label6.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.LightCoral;
            label6.Location = new Point(12, 323);
            label6.Name = "label6";
            label6.Size = new Size(129, 25);
            label6.TabIndex = 10;
            label6.Text = "Estado:";
            label6.TextAlign = ContentAlignment.TopRight;
            // 
            // Txt_Estado
            // 
            Txt_Estado.Location = new Point(161, 321);
            Txt_Estado.Name = "Txt_Estado";
            Txt_Estado.Size = new Size(125, 27);
            Txt_Estado.TabIndex = 11;
            // 
            // button1
            // 
            button1.Font = new Font("Tahoma", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.LightCoral;
            button1.Location = new Point(330, 371);
            button1.Name = "button1";
            button1.Size = new Size(115, 42);
            button1.TabIndex = 12;
            button1.Text = "&Salvar";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MistyRose;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(Txt_Estado);
            Controls.Add(label6);
            Controls.Add(Txt_Cidade);
            Controls.Add(label5);
            Controls.Add(Txt_Cep);
            Controls.Add(label4);
            Controls.Add(Txt_Endereco);
            Controls.Add(label3);
            Controls.Add(Txt_Nome);
            Controls.Add(label2);
            Controls.Add(Txt_Cpf);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox Txt_Cpf;
        private Label label2;
        private TextBox Txt_Nome;
        private Label label3;
        private TextBox Txt_Endereco;
        private Label label4;
        private TextBox Txt_Cep;
        private Label label5;
        private TextBox Txt_Cidade;
        private Label label6;
        private TextBox Txt_Estado;
        private Button button1;
    }
}
