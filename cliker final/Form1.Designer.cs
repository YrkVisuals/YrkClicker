namespace cliker_final
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cliker = new System.Windows.Forms.Button();
            this.Cookie = new System.Windows.Forms.Label();
            this.plus5 = new System.Windows.Forms.Button();
            this.plus10 = new System.Windows.Forms.Button();
            this.plus100 = new System.Windows.Forms.Button();
            this.plus1000 = new System.Windows.Forms.Button();
            this.plus1000sec = new System.Windows.Forms.Button();
            this.plus100sec = new System.Windows.Forms.Button();
            this.plus10sec = new System.Windows.Forms.Button();
            this.plus5sec = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.cookieSec = new System.Windows.Forms.Label();
            this.cheatPlus100 = new System.Windows.Forms.Button();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.panelTroll = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panelTroll.SuspendLayout();
            this.SuspendLayout();
            // 
            // cliker
            // 
            this.cliker.Location = new System.Drawing.Point(152, 246);
            this.cliker.Name = "cliker";
            this.cliker.Size = new System.Drawing.Size(505, 161);
            this.cliker.TabIndex = 0;
            this.cliker.Text = "cookie";
            this.cliker.UseVisualStyleBackColor = true;
            this.cliker.Click += new System.EventHandler(this.cliker_Click);
            // 
            // Cookie
            // 
            this.Cookie.AutoSize = true;
            this.Cookie.Location = new System.Drawing.Point(397, 97);
            this.Cookie.Name = "Cookie";
            this.Cookie.Size = new System.Drawing.Size(13, 13);
            this.Cookie.TabIndex = 1;
            this.Cookie.Text = "0";
            this.Cookie.Click += new System.EventHandler(this.Cookie_Click);
            // 
            // plus5
            // 
            this.plus5.Location = new System.Drawing.Point(582, 58);
            this.plus5.Name = "plus5";
            this.plus5.Size = new System.Drawing.Size(130, 23);
            this.plus5.TabIndex = 2;
            this.plus5.Text = "+5 / prix = 100";
            this.plus5.UseVisualStyleBackColor = true;
            this.plus5.Click += new System.EventHandler(this.plus5_Click);
            // 
            // plus10
            // 
            this.plus10.Location = new System.Drawing.Point(582, 87);
            this.plus10.Name = "plus10";
            this.plus10.Size = new System.Drawing.Size(130, 23);
            this.plus10.TabIndex = 3;
            this.plus10.Text = "+10 / prix = 1000";
            this.plus10.UseVisualStyleBackColor = true;
            this.plus10.Click += new System.EventHandler(this.plus10_Click);
            // 
            // plus100
            // 
            this.plus100.Location = new System.Drawing.Point(582, 116);
            this.plus100.Name = "plus100";
            this.plus100.Size = new System.Drawing.Size(130, 23);
            this.plus100.TabIndex = 4;
            this.plus100.Text = "+100 / prix = 10\'000";
            this.plus100.UseVisualStyleBackColor = true;
            this.plus100.Click += new System.EventHandler(this.plus100_Click);
            // 
            // plus1000
            // 
            this.plus1000.Location = new System.Drawing.Point(582, 145);
            this.plus1000.Name = "plus1000";
            this.plus1000.Size = new System.Drawing.Size(130, 23);
            this.plus1000.TabIndex = 5;
            this.plus1000.Text = "+1000 / prix = 1\'000\'000";
            this.plus1000.UseVisualStyleBackColor = true;
            this.plus1000.Click += new System.EventHandler(this.plus1000_Click);
            // 
            // plus1000sec
            // 
            this.plus1000sec.Location = new System.Drawing.Point(109, 145);
            this.plus1000sec.Name = "plus1000sec";
            this.plus1000sec.Size = new System.Drawing.Size(112, 23);
            this.plus1000sec.TabIndex = 9;
            this.plus1000sec.Text = "+1000 prix=100\'000";
            this.plus1000sec.UseVisualStyleBackColor = true;
            this.plus1000sec.Click += new System.EventHandler(this.plus1000sec_Click);
            // 
            // plus100sec
            // 
            this.plus100sec.Location = new System.Drawing.Point(109, 116);
            this.plus100sec.Name = "plus100sec";
            this.plus100sec.Size = new System.Drawing.Size(112, 23);
            this.plus100sec.TabIndex = 8;
            this.plus100sec.Text = "+100 prix=4000";
            this.plus100sec.UseVisualStyleBackColor = true;
            this.plus100sec.Click += new System.EventHandler(this.plus100sec_Click);
            // 
            // plus10sec
            // 
            this.plus10sec.Location = new System.Drawing.Point(109, 87);
            this.plus10sec.Name = "plus10sec";
            this.plus10sec.Size = new System.Drawing.Size(112, 23);
            this.plus10sec.TabIndex = 7;
            this.plus10sec.Text = "+10 prix=300";
            this.plus10sec.UseVisualStyleBackColor = true;
            this.plus10sec.Click += new System.EventHandler(this.plus10sec_Click);
            // 
            // plus5sec
            // 
            this.plus5sec.Location = new System.Drawing.Point(109, 58);
            this.plus5sec.Name = "plus5sec";
            this.plus5sec.Size = new System.Drawing.Size(112, 23);
            this.plus5sec.TabIndex = 6;
            this.plus5sec.Text = "+5 prix=20";
            this.plus5sec.UseVisualStyleBackColor = true;
            this.plus5sec.Click += new System.EventHandler(this.plus5sec_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(309, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "j\'en ai gros sur le cookiewookie clicker";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // cookieSec
            // 
            this.cookieSec.AutoSize = true;
            this.cookieSec.Location = new System.Drawing.Point(309, 68);
            this.cookieSec.Name = "cookieSec";
            this.cookieSec.Size = new System.Drawing.Size(32, 13);
            this.cookieSec.TabIndex = 11;
            this.cookieSec.Text = "+ 0/s";
            this.cookieSec.Visible = false;
            this.cookieSec.Click += new System.EventHandler(this.cookieSec_Click);
            // 
            // cheatPlus100
            // 
            this.cheatPlus100.Location = new System.Drawing.Point(368, 183);
            this.cheatPlus100.Name = "cheatPlus100";
            this.cheatPlus100.Size = new System.Drawing.Size(75, 23);
            this.cheatPlus100.TabIndex = 12;
            this.cheatPlus100.Text = "cheat";
            this.cheatPlus100.UseVisualStyleBackColor = true;
            this.cheatPlus100.Visible = false;
            this.cheatPlus100.Click += new System.EventHandler(this.cheatPlus100_Click);
            // 
            // panelTroll
            // 
            this.panelTroll.Controls.Add(this.label2);
            this.panelTroll.Location = new System.Drawing.Point(12, 12);
            this.panelTroll.Name = "panelTroll";
            this.panelTroll.Size = new System.Drawing.Size(776, 411);
            this.panelTroll.TabIndex = 13;
            this.panelTroll.Visible = false;
            this.panelTroll.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTroll_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "gg ta gagne";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelTroll);
            this.Controls.Add(this.cheatPlus100);
            this.Controls.Add(this.cookieSec);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.plus1000sec);
            this.Controls.Add(this.plus100sec);
            this.Controls.Add(this.plus10sec);
            this.Controls.Add(this.plus5sec);
            this.Controls.Add(this.plus1000);
            this.Controls.Add(this.plus100);
            this.Controls.Add(this.plus10);
            this.Controls.Add(this.plus5);
            this.Controls.Add(this.Cookie);
            this.Controls.Add(this.cliker);
            this.Name = "Form1";
            this.Text = "YrkCliker";
            this.panelTroll.ResumeLayout(false);
            this.panelTroll.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cliker;
        private System.Windows.Forms.Label Cookie;
        private System.Windows.Forms.Button plus5;
        private System.Windows.Forms.Button plus10;
        private System.Windows.Forms.Button plus100;
        private System.Windows.Forms.Button plus1000;
        private System.Windows.Forms.Button plus1000sec;
        private System.Windows.Forms.Button plus100sec;
        private System.Windows.Forms.Button plus10sec;
        private System.Windows.Forms.Button plus5sec;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label cookieSec;
        private System.Windows.Forms.Button cheatPlus100;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.Panel panelTroll;
        private System.Windows.Forms.Label label2;
    }
}

