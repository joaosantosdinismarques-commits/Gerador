namespace Gerador
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttongerar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.checkBoxcontar = new System.Windows.Forms.CheckBox();
            this.checkBoxtotal = new System.Windows.Forms.CheckBox();
            this.checkBoxmaximo = new System.Windows.Forms.CheckBox();
            this.checkBoxmedia = new System.Windows.Forms.CheckBox();
            this.buttonlimpar = new System.Windows.Forms.Button();
            this.buttoncalcular = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(20, 20);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(258, 346);
            this.textBox1.TabIndex = 1;
            // 
            // buttongerar
            // 
            this.buttongerar.Location = new System.Drawing.Point(41, 388);
            this.buttongerar.Name = "buttongerar";
            this.buttongerar.Size = new System.Drawing.Size(87, 31);
            this.buttongerar.TabIndex = 2;
            this.buttongerar.Text = "Gerar";
            this.buttongerar.UseVisualStyleBackColor = true;
            this.buttongerar.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.checkBoxcontar);
            this.groupBox1.Controls.Add(this.checkBoxtotal);
            this.groupBox1.Controls.Add(this.checkBoxmaximo);
            this.groupBox1.Controls.Add(this.checkBoxmedia);
            this.groupBox1.Location = new System.Drawing.Point(350, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(206, 209);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Estatísticas";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(126, 134);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 20);
            this.label4.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(103, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 20);
            this.label3.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(100, 72);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 20);
            this.label2.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(89, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 6;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(93, 130);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(27, 26);
            this.textBox2.TabIndex = 4;
            this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // checkBoxcontar
            // 
            this.checkBoxcontar.AutoSize = true;
            this.checkBoxcontar.Location = new System.Drawing.Point(15, 130);
            this.checkBoxcontar.Name = "checkBoxcontar";
            this.checkBoxcontar.Size = new System.Drawing.Size(83, 24);
            this.checkBoxcontar.TabIndex = 3;
            this.checkBoxcontar.Text = "Contar";
            this.checkBoxcontar.UseVisualStyleBackColor = true;
            this.checkBoxcontar.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // checkBoxtotal
            // 
            this.checkBoxtotal.AutoSize = true;
            this.checkBoxtotal.Location = new System.Drawing.Point(15, 100);
            this.checkBoxtotal.Name = "checkBoxtotal";
            this.checkBoxtotal.Size = new System.Drawing.Size(70, 24);
            this.checkBoxtotal.TabIndex = 2;
            this.checkBoxtotal.Text = "Total";
            this.checkBoxtotal.UseVisualStyleBackColor = true;
            this.checkBoxtotal.CheckedChanged += new System.EventHandler(this.checktotal_CheckedChanged);
            // 
            // checkBoxmaximo
            // 
            this.checkBoxmaximo.AutoSize = true;
            this.checkBoxmaximo.Location = new System.Drawing.Point(15, 70);
            this.checkBoxmaximo.Name = "checkBoxmaximo";
            this.checkBoxmaximo.Size = new System.Drawing.Size(89, 24);
            this.checkBoxmaximo.TabIndex = 1;
            this.checkBoxmaximo.Text = "Máximo";
            this.checkBoxmaximo.UseVisualStyleBackColor = true;
            this.checkBoxmaximo.CheckedChanged += new System.EventHandler(this.checkBoxmaximo_CheckedChanged);
            // 
            // checkBoxmedia
            // 
            this.checkBoxmedia.AutoSize = true;
            this.checkBoxmedia.Location = new System.Drawing.Point(15, 38);
            this.checkBoxmedia.Name = "checkBoxmedia";
            this.checkBoxmedia.Size = new System.Drawing.Size(78, 24);
            this.checkBoxmedia.TabIndex = 0;
            this.checkBoxmedia.Text = "Média";
            this.checkBoxmedia.UseVisualStyleBackColor = true;
            // 
            // buttonlimpar
            // 
            this.buttonlimpar.Location = new System.Drawing.Point(288, 388);
            this.buttonlimpar.Name = "buttonlimpar";
            this.buttonlimpar.Size = new System.Drawing.Size(87, 31);
            this.buttonlimpar.TabIndex = 4;
            this.buttonlimpar.Text = "Limpar";
            this.buttonlimpar.UseVisualStyleBackColor = true;
            this.buttonlimpar.Click += new System.EventHandler(this.buttoncancelar_Click);
            // 
            // buttoncalcular
            // 
            this.buttoncalcular.Enabled = false;
            this.buttoncalcular.Location = new System.Drawing.Point(174, 388);
            this.buttoncalcular.Name = "buttoncalcular";
            this.buttoncalcular.Size = new System.Drawing.Size(87, 31);
            this.buttoncalcular.TabIndex = 5;
            this.buttoncalcular.Text = "Calcular";
            this.buttoncalcular.UseVisualStyleBackColor = true;
            this.buttoncalcular.Click += new System.EventHandler(this.button2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttoncalcular);
            this.Controls.Add(this.buttonlimpar);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttongerar);
            this.Controls.Add(this.textBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button buttongerar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBoxcontar;
        private System.Windows.Forms.CheckBox checkBoxtotal;
        private System.Windows.Forms.CheckBox checkBoxmaximo;
        private System.Windows.Forms.CheckBox checkBoxmedia;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button buttonlimpar;
        private System.Windows.Forms.Button buttoncalcular;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}

