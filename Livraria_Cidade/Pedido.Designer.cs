namespace Livraria_Cidade
{
    partial class Pedido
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
            this.chkMarcaPagina = new System.Windows.Forms.CheckBox();
            this.chkCapaDura = new System.Windows.Forms.CheckBox();
            this.chkContraCapa = new System.Windows.Forms.CheckBox();
            this.chkColecao = new System.Windows.Forms.CheckBox();
            this.grbExtras = new System.Windows.Forms.GroupBox();
            this.dgvPedido = new System.Windows.Forms.DataGridView();
            this.cmbTiposLivros = new System.Windows.Forms.ComboBox();
            this.lblValorLivro = new System.Windows.Forms.Label();
            this.txtValorLivro = new System.Windows.Forms.TextBox();
            this.txtValorOpcionais = new System.Windows.Forms.TextBox();
            this.txtPagar = new System.Windows.Forms.TextBox();
            this.lblValorOpcionais = new System.Windows.Forms.Label();
            this.lblValorPagar = new System.Windows.Forms.Label();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblPesquisar = new System.Windows.Forms.Label();
            this.txtPesuisar = new System.Windows.Forms.TextBox();
            this.grbExtras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).BeginInit();
            this.SuspendLayout();
            // 
            // chkMarcaPagina
            // 
            this.chkMarcaPagina.AutoSize = true;
            this.chkMarcaPagina.Location = new System.Drawing.Point(13, 19);
            this.chkMarcaPagina.Name = "chkMarcaPagina";
            this.chkMarcaPagina.Size = new System.Drawing.Size(92, 17);
            this.chkMarcaPagina.TabIndex = 0;
            this.chkMarcaPagina.Text = "Marca Pagina";
            this.chkMarcaPagina.UseVisualStyleBackColor = true;
            // 
            // chkCapaDura
            // 
            this.chkCapaDura.AutoSize = true;
            this.chkCapaDura.Location = new System.Drawing.Point(13, 56);
            this.chkCapaDura.Name = "chkCapaDura";
            this.chkCapaDura.Size = new System.Drawing.Size(77, 17);
            this.chkCapaDura.TabIndex = 1;
            this.chkCapaDura.Text = "Capa Dura";
            this.chkCapaDura.UseVisualStyleBackColor = true;
            // 
            // chkContraCapa
            // 
            this.chkContraCapa.AutoSize = true;
            this.chkContraCapa.Location = new System.Drawing.Point(114, 19);
            this.chkContraCapa.Name = "chkContraCapa";
            this.chkContraCapa.Size = new System.Drawing.Size(85, 17);
            this.chkContraCapa.TabIndex = 2;
            this.chkContraCapa.Text = "Contra Capa";
            this.chkContraCapa.UseVisualStyleBackColor = true;
            // 
            // chkColecao
            // 
            this.chkColecao.AutoSize = true;
            this.chkColecao.Location = new System.Drawing.Point(120, 56);
            this.chkColecao.Name = "chkColecao";
            this.chkColecao.Size = new System.Drawing.Size(65, 17);
            this.chkColecao.TabIndex = 3;
            this.chkColecao.Text = "Coleção";
            this.chkColecao.UseVisualStyleBackColor = true;
            this.chkColecao.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
            // 
            // grbExtras
            // 
            this.grbExtras.Controls.Add(this.chkMarcaPagina);
            this.grbExtras.Controls.Add(this.chkColecao);
            this.grbExtras.Controls.Add(this.chkCapaDura);
            this.grbExtras.Controls.Add(this.chkContraCapa);
            this.grbExtras.Location = new System.Drawing.Point(30, 81);
            this.grbExtras.Name = "grbExtras";
            this.grbExtras.Size = new System.Drawing.Size(200, 100);
            this.grbExtras.TabIndex = 4;
            this.grbExtras.TabStop = false;
            this.grbExtras.Text = "Extras";
            // 
            // dgvPedido
            // 
            this.dgvPedido.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedido.Location = new System.Drawing.Point(144, 213);
            this.dgvPedido.Name = "dgvPedido";
            this.dgvPedido.Size = new System.Drawing.Size(492, 150);
            this.dgvPedido.TabIndex = 5;
            // 
            // cmbTiposLivros
            // 
            this.cmbTiposLivros.FormattingEnabled = true;
            this.cmbTiposLivros.Location = new System.Drawing.Point(30, 40);
            this.cmbTiposLivros.Name = "cmbTiposLivros";
            this.cmbTiposLivros.Size = new System.Drawing.Size(121, 21);
            this.cmbTiposLivros.TabIndex = 6;
            this.cmbTiposLivros.Text = "TIPOS DE JOGOS";
            // 
            // lblValorLivro
            // 
            this.lblValorLivro.AutoSize = true;
            this.lblValorLivro.Location = new System.Drawing.Point(308, 52);
            this.lblValorLivro.Name = "lblValorLivro";
            this.lblValorLivro.Size = new System.Drawing.Size(78, 13);
            this.lblValorLivro.TabIndex = 7;
            this.lblValorLivro.Text = "VALOR LIVRO";
            // 
            // txtValorLivro
            // 
            this.txtValorLivro.Location = new System.Drawing.Point(307, 81);
            this.txtValorLivro.Name = "txtValorLivro";
            this.txtValorLivro.Size = new System.Drawing.Size(100, 20);
            this.txtValorLivro.TabIndex = 8;
            // 
            // txtValorOpcionais
            // 
            this.txtValorOpcionais.Location = new System.Drawing.Point(478, 80);
            this.txtValorOpcionais.Name = "txtValorOpcionais";
            this.txtValorOpcionais.Size = new System.Drawing.Size(100, 20);
            this.txtValorOpcionais.TabIndex = 9;
            // 
            // txtPagar
            // 
            this.txtPagar.Location = new System.Drawing.Point(635, 81);
            this.txtPagar.Name = "txtPagar";
            this.txtPagar.Size = new System.Drawing.Size(100, 20);
            this.txtPagar.TabIndex = 10;
            // 
            // lblValorOpcionais
            // 
            this.lblValorOpcionais.AutoSize = true;
            this.lblValorOpcionais.Location = new System.Drawing.Point(475, 48);
            this.lblValorOpcionais.Name = "lblValorOpcionais";
            this.lblValorOpcionais.Size = new System.Drawing.Size(130, 13);
            this.lblValorOpcionais.TabIndex = 12;
            this.lblValorOpcionais.Text = "VALOR DOS OPCIONAIS";
            // 
            // lblValorPagar
            // 
            this.lblValorPagar.AutoSize = true;
            this.lblValorPagar.Location = new System.Drawing.Point(685, 52);
            this.lblValorPagar.Name = "lblValorPagar";
            this.lblValorPagar.Size = new System.Drawing.Size(93, 13);
            this.lblValorPagar.TabIndex = 13;
            this.lblValorPagar.Text = "VALOR A PAGAR";
            this.lblValorPagar.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(135, 386);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(75, 23);
            this.btnSalvar.TabIndex = 15;
            this.btnSalvar.Text = "SALVAR";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // btnSair
            // 
            this.btnSair.Location = new System.Drawing.Point(242, 386);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(75, 23);
            this.btnSair.TabIndex = 16;
            this.btnSair.Text = "SAIR";
            this.btnSair.UseVisualStyleBackColor = true;
            // 
            // btnNovo
            // 
            this.btnNovo.Location = new System.Drawing.Point(365, 386);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(75, 23);
            this.btnNovo.TabIndex = 17;
            this.btnNovo.Text = "NOVO";
            this.btnNovo.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(513, 386);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 18;
            this.btnCalcular.Text = "CALCULAR";
            this.btnCalcular.UseVisualStyleBackColor = true;
            // 
            // lblPesquisar
            // 
            this.lblPesquisar.AutoSize = true;
            this.lblPesquisar.Location = new System.Drawing.Point(325, 138);
            this.lblPesquisar.Name = "lblPesquisar";
            this.lblPesquisar.Size = new System.Drawing.Size(53, 13);
            this.lblPesquisar.TabIndex = 20;
            this.lblPesquisar.Text = "Pesquisar";
            // 
            // txtPesuisar
            // 
            this.txtPesuisar.Location = new System.Drawing.Point(384, 138);
            this.txtPesuisar.Name = "txtPesuisar";
            this.txtPesuisar.Size = new System.Drawing.Size(100, 20);
            this.txtPesuisar.TabIndex = 21;
            // 
            // Pedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtPesuisar);
            this.Controls.Add(this.lblPesquisar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnNovo);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.lblValorPagar);
            this.Controls.Add(this.lblValorOpcionais);
            this.Controls.Add(this.txtPagar);
            this.Controls.Add(this.txtValorOpcionais);
            this.Controls.Add(this.txtValorLivro);
            this.Controls.Add(this.lblValorLivro);
            this.Controls.Add(this.cmbTiposLivros);
            this.Controls.Add(this.dgvPedido);
            this.Controls.Add(this.grbExtras);
            this.Name = "Pedido";
            this.Text = "Pedido";
            this.grbExtras.ResumeLayout(false);
            this.grbExtras.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedido)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkMarcaPagina;
        private System.Windows.Forms.CheckBox chkCapaDura;
        private System.Windows.Forms.CheckBox chkContraCapa;
        private System.Windows.Forms.CheckBox chkColecao;
        private System.Windows.Forms.GroupBox grbExtras;
        private System.Windows.Forms.DataGridView dgvPedido;
        private System.Windows.Forms.ComboBox cmbTiposLivros;
        private System.Windows.Forms.Label lblValorLivro;
        private System.Windows.Forms.TextBox txtValorLivro;
        private System.Windows.Forms.TextBox txtValorOpcionais;
        private System.Windows.Forms.TextBox txtPagar;
        private System.Windows.Forms.Label lblValorOpcionais;
        private System.Windows.Forms.Label lblValorPagar;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblPesquisar;
        private System.Windows.Forms.TextBox txtPesuisar;
    }
}