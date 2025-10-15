namespace ProfessorNovo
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
            this.txt_colocar = new System.Windows.Forms.TextBox();
            this.btn_adicionar = new System.Windows.Forms.Button();
            this.listBox_lista = new System.Windows.Forms.ListBox();
            this.btn_tirar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_colocar
            // 
            this.txt_colocar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_colocar.Location = new System.Drawing.Point(12, 46);
            this.txt_colocar.Name = "txt_colocar";
            this.txt_colocar.Size = new System.Drawing.Size(423, 38);
            this.txt_colocar.TabIndex = 0;
            // 
            // btn_adicionar
            // 
            this.btn_adicionar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_adicionar.Location = new System.Drawing.Point(483, 43);
            this.btn_adicionar.Name = "btn_adicionar";
            this.btn_adicionar.Size = new System.Drawing.Size(216, 42);
            this.btn_adicionar.TabIndex = 1;
            this.btn_adicionar.Text = "Adicionar";
            this.btn_adicionar.UseVisualStyleBackColor = true;
            this.btn_adicionar.Click += new System.EventHandler(this.btn_adicionar_Click);
            // 
            // listBox_lista
            // 
            this.listBox_lista.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBox_lista.FormattingEnabled = true;
            this.listBox_lista.ItemHeight = 31;
            this.listBox_lista.Location = new System.Drawing.Point(12, 112);
            this.listBox_lista.Name = "listBox_lista";
            this.listBox_lista.Size = new System.Drawing.Size(423, 221);
            this.listBox_lista.TabIndex = 2;
            this.listBox_lista.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // btn_tirar
            // 
            this.btn_tirar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tirar.Location = new System.Drawing.Point(483, 122);
            this.btn_tirar.Name = "btn_tirar";
            this.btn_tirar.Size = new System.Drawing.Size(216, 42);
            this.btn_tirar.TabIndex = 3;
            this.btn_tirar.Text = "Remover";
            this.btn_tirar.UseVisualStyleBackColor = true;
            this.btn_tirar.Click += new System.EventHandler(this.btn_tirar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_tirar);
            this.Controls.Add(this.listBox_lista);
            this.Controls.Add(this.btn_adicionar);
            this.Controls.Add(this.txt_colocar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_colocar;
        private System.Windows.Forms.Button btn_adicionar;
        private System.Windows.Forms.ListBox listBox_lista;
        private System.Windows.Forms.Button btn_tirar;
    }
}

