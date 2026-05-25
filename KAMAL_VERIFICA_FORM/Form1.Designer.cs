namespace KAMAL_VERIFICA_FORM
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
            zonalabel = new GroupBox();
            convertiinf = new Button();
            temperaturacorrente = new Label();
            label1 = new Label();
            zonanuovatemperatura = new GroupBox();
            buttonf = new Button();
            buttonk = new Button();
            buttonc = new Button();
            valore = new TextBox();
            label2 = new Label();
            zonaoperazioni = new GroupBox();
            maggiore = new Button();
            minore = new Button();
            differenza = new Button();
            somma = new Button();
            operando = new TextBox();
            label3 = new Label();
            zonalabel.SuspendLayout();
            zonanuovatemperatura.SuspendLayout();
            zonaoperazioni.SuspendLayout();
            SuspendLayout();
            // 
            // zonalabel
            // 
            zonalabel.BackColor = SystemColors.ButtonHighlight;
            zonalabel.Controls.Add(convertiinf);
            zonalabel.Controls.Add(temperaturacorrente);
            zonalabel.Controls.Add(label1);
            zonalabel.Location = new Point(35, 26);
            zonalabel.Name = "zonalabel";
            zonalabel.Size = new Size(722, 126);
            zonalabel.TabIndex = 0;
            zonalabel.TabStop = false;
            // 
            // convertiinf
            // 
            convertiinf.BackColor = SystemColors.MenuHighlight;
            convertiinf.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            convertiinf.ForeColor = SystemColors.ButtonFace;
            convertiinf.Location = new Point(570, 43);
            convertiinf.Name = "convertiinf";
            convertiinf.Size = new Size(115, 41);
            convertiinf.TabIndex = 2;
            convertiinf.Text = "Converti in °F";
            convertiinf.UseVisualStyleBackColor = false;
            convertiinf.Click += convertiinf_Click;
            // 
            // temperaturacorrente
            // 
            temperaturacorrente.AutoSize = true;
            temperaturacorrente.Font = new Font("Arial", 32.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            temperaturacorrente.Location = new Point(17, 29);
            temperaturacorrente.Name = "temperaturacorrente";
            temperaturacorrente.Size = new Size(166, 49);
            temperaturacorrente.TabIndex = 1;
            temperaturacorrente.Text = "0.00 °C";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonShadow;
            label1.Location = new Point(17, 97);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 0;
            label1.Text = "lblDisplay";
            // 
            // zonanuovatemperatura
            // 
            zonanuovatemperatura.Controls.Add(buttonf);
            zonanuovatemperatura.Controls.Add(buttonk);
            zonanuovatemperatura.Controls.Add(buttonc);
            zonanuovatemperatura.Controls.Add(valore);
            zonanuovatemperatura.Controls.Add(label2);
            zonanuovatemperatura.ForeColor = SystemColors.ControlDarkDark;
            zonanuovatemperatura.Location = new Point(35, 158);
            zonanuovatemperatura.Name = "zonanuovatemperatura";
            zonanuovatemperatura.Size = new Size(341, 250);
            zonanuovatemperatura.TabIndex = 1;
            zonanuovatemperatura.TabStop = false;
            zonanuovatemperatura.Text = "Nuova Temperatura";
            // 
            // buttonf
            // 
            buttonf.Location = new Point(242, 115);
            buttonf.Name = "buttonf";
            buttonf.Size = new Size(75, 23);
            buttonf.TabIndex = 4;
            buttonf.Text = "F";
            buttonf.UseVisualStyleBackColor = true;
            buttonf.Click += buttonf_Click;
            // 
            // buttonk
            // 
            buttonk.Location = new Point(134, 115);
            buttonk.Name = "buttonk";
            buttonk.Size = new Size(75, 23);
            buttonk.TabIndex = 3;
            buttonk.Text = "K";
            buttonk.UseVisualStyleBackColor = true;
            buttonk.Click += buttonk_Click;
            // 
            // buttonc
            // 
            buttonc.Location = new Point(17, 115);
            buttonc.Name = "buttonc";
            buttonc.Size = new Size(75, 23);
            buttonc.TabIndex = 2;
            buttonc.Text = "C";
            buttonc.UseVisualStyleBackColor = true;
            buttonc.Click += buttonc_Click;
            // 
            // valore
            // 
            valore.Location = new Point(17, 65);
            valore.Name = "valore";
            valore.Size = new Size(300, 23);
            valore.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 38);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Valore";
            label2.Click += label2_Click;
            // 
            // zonaoperazioni
            // 
            zonaoperazioni.Controls.Add(maggiore);
            zonaoperazioni.Controls.Add(minore);
            zonaoperazioni.Controls.Add(differenza);
            zonaoperazioni.Controls.Add(somma);
            zonaoperazioni.Controls.Add(operando);
            zonaoperazioni.Controls.Add(label3);
            zonaoperazioni.ForeColor = SystemColors.ControlDarkDark;
            zonaoperazioni.Location = new Point(396, 158);
            zonaoperazioni.Name = "zonaoperazioni";
            zonaoperazioni.Size = new Size(361, 250);
            zonaoperazioni.TabIndex = 2;
            zonaoperazioni.TabStop = false;
            zonaoperazioni.Text = "Operazioni (°C)";
            // 
            // maggiore
            // 
            maggiore.Location = new Point(268, 115);
            maggiore.Name = "maggiore";
            maggiore.Size = new Size(60, 23);
            maggiore.TabIndex = 9;
            maggiore.Text = ">";
            maggiore.UseVisualStyleBackColor = true;
            maggiore.Click += maggiore_Click;
            // 
            // minore
            // 
            minore.Location = new Point(190, 115);
            minore.Name = "minore";
            minore.Size = new Size(60, 23);
            minore.TabIndex = 8;
            minore.Text = "<";
            minore.UseVisualStyleBackColor = true;
            minore.Click += minore_Click;
            // 
            // differenza
            // 
            differenza.Location = new Point(110, 115);
            differenza.Name = "differenza";
            differenza.Size = new Size(60, 23);
            differenza.TabIndex = 7;
            differenza.Text = "-";
            differenza.UseVisualStyleBackColor = true;
            differenza.Click += differenza_Click;
            // 
            // somma
            // 
            somma.Location = new Point(28, 115);
            somma.Name = "somma";
            somma.Size = new Size(60, 23);
            somma.TabIndex = 5;
            somma.Text = "+";
            somma.UseVisualStyleBackColor = true;
            somma.Click += somma_Click;
            // 
            // operando
            // 
            operando.Location = new Point(28, 65);
            operando.Name = "operando";
            operando.Size = new Size(300, 23);
            operando.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(28, 38);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 5;
            label3.Text = "Operando";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(zonaoperazioni);
            Controls.Add(zonanuovatemperatura);
            Controls.Add(zonalabel);
            Name = "Form1";
            Text = "Form1";
            zonalabel.ResumeLayout(false);
            zonalabel.PerformLayout();
            zonanuovatemperatura.ResumeLayout(false);
            zonanuovatemperatura.PerformLayout();
            zonaoperazioni.ResumeLayout(false);
            zonaoperazioni.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox zonalabel;
        private Label temperaturacorrente;
        private Label label1;
        private GroupBox zonanuovatemperatura;
        private GroupBox zonaoperazioni;
        private Button convertiinf;
        private TextBox valore;
        private Label label2;
        private Button buttonf;
        private Button buttonk;
        private Button buttonc;
        private Button maggiore;
        private Button minore;
        private Button differenza;
        private Button somma;
        private TextBox operando;
        private Label label3;
    }
}
