namespace exam_server
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tb_input = new System.Windows.Forms.TextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btn_send_text = new System.Windows.Forms.Button();
            this.btn_send_file = new System.Windows.Forms.Button();
            this.tb_print = new System.Windows.Forms.TextBox();
            this.pb = new System.Windows.Forms.PictureBox();
            this.tb_logs = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pb)).BeginInit();
            this.SuspendLayout();
            // 
            // tb_input
            // 
            this.tb_input.Location = new System.Drawing.Point(12, 362);
            this.tb_input.Multiline = true;
            this.tb_input.Name = "tb_input";
            this.tb_input.Size = new System.Drawing.Size(500, 76);
            this.tb_input.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // btn_send_text
            // 
            this.btn_send_text.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_send_text.Location = new System.Drawing.Point(518, 362);
            this.btn_send_text.Name = "btn_send_text";
            this.btn_send_text.Size = new System.Drawing.Size(144, 76);
            this.btn_send_text.TabIndex = 2;
            this.btn_send_text.Text = "Надіслати текст";
            this.btn_send_text.UseVisualStyleBackColor = true;
            this.btn_send_text.Click += new System.EventHandler(this.btn_send_text_Click);
            // 
            // btn_send_file
            // 
            this.btn_send_file.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btn_send_file.Location = new System.Drawing.Point(668, 362);
            this.btn_send_file.Name = "btn_send_file";
            this.btn_send_file.Size = new System.Drawing.Size(144, 76);
            this.btn_send_file.TabIndex = 3;
            this.btn_send_file.Text = "Надіслати файл";
            this.btn_send_file.UseVisualStyleBackColor = true;
            this.btn_send_file.Click += new System.EventHandler(this.btn_send_file_Click);
            // 
            // tb_print
            // 
            this.tb_print.Location = new System.Drawing.Point(12, 12);
            this.tb_print.Multiline = true;
            this.tb_print.Name = "tb_print";
            this.tb_print.Size = new System.Drawing.Size(334, 344);
            this.tb_print.TabIndex = 4;
            // 
            // pb
            // 
            this.pb.Location = new System.Drawing.Point(518, 12);
            this.pb.Name = "pb";
            this.pb.Size = new System.Drawing.Size(290, 344);
            this.pb.TabIndex = 5;
            this.pb.TabStop = false;
            // 
            // tb_logs
            // 
            this.tb_logs.Location = new System.Drawing.Point(352, 12);
            this.tb_logs.Multiline = true;
            this.tb_logs.Name = "tb_logs";
            this.tb_logs.Size = new System.Drawing.Size(160, 344);
            this.tb_logs.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 450);
            this.Controls.Add(this.tb_logs);
            this.Controls.Add(this.pb);
            this.Controls.Add(this.tb_print);
            this.Controls.Add(this.btn_send_file);
            this.Controls.Add(this.btn_send_text);
            this.Controls.Add(this.tb_input);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb_input;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btn_send_text;
        private System.Windows.Forms.Button btn_send_file;
        private System.Windows.Forms.TextBox tb_print;
        private System.Windows.Forms.PictureBox pb;
        private System.Windows.Forms.TextBox tb_logs;
    }
}

