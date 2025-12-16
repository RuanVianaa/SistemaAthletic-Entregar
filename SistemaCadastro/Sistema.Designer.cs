namespace SistemaCadastro
{
    partial class Sistema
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sistema));
			this.panel1 = new System.Windows.Forms.Panel();
			this.marcador = new System.Windows.Forms.Panel();
			this.btnBusca = new System.Windows.Forms.Button();
			this.btnCadastra = new System.Windows.Forms.Button();
			this.panel2 = new System.Windows.Forms.Panel();
			this.panel3 = new System.Windows.Forms.Panel();
			this.panel4 = new System.Windows.Forms.Panel();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.tabControl1 = new System.Windows.Forms.TabControl();
			this.tabCadastrar = new System.Windows.Forms.TabPage();
			this.txtTelefone = new System.Windows.Forms.MaskedTextBox();
			this.txtCpf = new System.Windows.Forms.MaskedTextBox();
			this.comboPlano = new System.Windows.Forms.ComboBox();
			this.label6 = new System.Windows.Forms.Label();
			this.BtnConfirmaCadastro = new System.Windows.Forms.Button();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.tabBuscar = new System.Windows.Forms.TabPage();
			this.btnAlterar = new System.Windows.Forms.Button();
			this.btnRemoveBanda = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.txtBusca = new System.Windows.Forms.TextBox();
			this.dgAlunos = new System.Windows.Forms.DataGridView();
			this.tabAlterar = new System.Windows.Forms.TabPage();
			this.label7 = new System.Windows.Forms.Label();
			this.txtAlteraNome = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.btnConfirmaAlteracao = new System.Windows.Forms.Button();
			this.lblMensagem = new System.Windows.Forms.Label();
			this.button2 = new System.Windows.Forms.Button();
			this.txtAlteraCpf = new System.Windows.Forms.MaskedTextBox();
			this.txtAlteraTelefone = new System.Windows.Forms.MaskedTextBox();
			this.cbAlteracomboPlano = new System.Windows.Forms.ComboBox();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.tabControl1.SuspendLayout();
			this.tabCadastrar.SuspendLayout();
			this.tabBuscar.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgAlunos)).BeginInit();
			this.tabAlterar.SuspendLayout();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.panel1.Controls.Add(this.marcador);
			this.panel1.Controls.Add(this.btnBusca);
			this.panel1.Controls.Add(this.btnCadastra);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
			this.panel1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(155, 435);
			this.panel1.TabIndex = 0;
			// 
			// marcador
			// 
			this.marcador.BackColor = System.Drawing.Color.Chartreuse;
			this.marcador.Location = new System.Drawing.Point(1, 85);
			this.marcador.Name = "marcador";
			this.marcador.Size = new System.Drawing.Size(10, 36);
			this.marcador.TabIndex = 8;
			// 
			// btnBusca
			// 
			this.btnBusca.FlatAppearance.BorderSize = 0;
			this.btnBusca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBusca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
			this.btnBusca.ForeColor = System.Drawing.Color.White;
			this.btnBusca.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnBusca.Location = new System.Drawing.Point(16, 128);
			this.btnBusca.Name = "btnBusca";
			this.btnBusca.Size = new System.Drawing.Size(131, 49);
			this.btnBusca.TabIndex = 5;
			this.btnBusca.Text = "&Buscar Alunos";
			this.btnBusca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnBusca.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnBusca.UseVisualStyleBackColor = true;
			this.btnBusca.Click += new System.EventHandler(this.btnBusca_Click);
			// 
			// btnCadastra
			// 
			this.btnCadastra.FlatAppearance.BorderSize = 0;
			this.btnCadastra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnCadastra.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
			this.btnCadastra.ForeColor = System.Drawing.Color.White;
			this.btnCadastra.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnCadastra.Location = new System.Drawing.Point(16, 81);
			this.btnCadastra.Name = "btnCadastra";
			this.btnCadastra.Size = new System.Drawing.Size(131, 49);
			this.btnCadastra.TabIndex = 3;
			this.btnCadastra.Text = "&Cadastrar Aluno";
			this.btnCadastra.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnCadastra.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnCadastra.UseVisualStyleBackColor = true;
			this.btnCadastra.Click += new System.EventHandler(this.btnCadastra_Click);
			// 
			// panel2
			// 
			this.panel2.BackColor = System.Drawing.Color.Black;
			this.panel2.Controls.Add(this.panel3);
			this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel2.Location = new System.Drawing.Point(155, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new System.Drawing.Size(672, 23);
			this.panel2.TabIndex = 1;
			// 
			// panel3
			// 
			this.panel3.Location = new System.Drawing.Point(45, 37);
			this.panel3.Name = "panel3";
			this.panel3.Size = new System.Drawing.Size(125, 131);
			this.panel3.TabIndex = 2;
			// 
			// panel4
			// 
			this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
			this.panel4.Controls.Add(this.pictureBox1);
			this.panel4.Location = new System.Drawing.Point(239, 25);
			this.panel4.Name = "panel4";
			this.panel4.Size = new System.Drawing.Size(134, 126);
			this.panel4.TabIndex = 2;
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
			this.pictureBox1.Image = global::SistemaCadastro.Properties.Resources.AtlethicSystem;
			this.pictureBox1.Location = new System.Drawing.Point(3, 3);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(128, 121);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox1.TabIndex = 3;
			this.pictureBox1.TabStop = false;
			// 
			// tabControl1
			// 
			this.tabControl1.Controls.Add(this.tabCadastrar);
			this.tabControl1.Controls.Add(this.tabBuscar);
			this.tabControl1.Controls.Add(this.tabAlterar);
			this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
			this.tabControl1.Location = new System.Drawing.Point(155, 157);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(672, 278);
			this.tabControl1.TabIndex = 9;
			// 
			// tabCadastrar
			// 
			this.tabCadastrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.tabCadastrar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.tabCadastrar.Controls.Add(this.txtTelefone);
			this.tabCadastrar.Controls.Add(this.txtCpf);
			this.tabCadastrar.Controls.Add(this.comboPlano);
			this.tabCadastrar.Controls.Add(this.label6);
			this.tabCadastrar.Controls.Add(this.BtnConfirmaCadastro);
			this.tabCadastrar.Controls.Add(this.txtNome);
			this.tabCadastrar.Controls.Add(this.label3);
			this.tabCadastrar.Controls.Add(this.label2);
			this.tabCadastrar.Controls.Add(this.label4);
			this.tabCadastrar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tabCadastrar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(234)))), ((int)(((byte)(234)))));
			this.tabCadastrar.Location = new System.Drawing.Point(4, 25);
			this.tabCadastrar.Name = "tabCadastrar";
			this.tabCadastrar.Padding = new System.Windows.Forms.Padding(3);
			this.tabCadastrar.Size = new System.Drawing.Size(664, 249);
			this.tabCadastrar.TabIndex = 0;
			this.tabCadastrar.Text = "Cadastrar";
			// 
			// txtTelefone
			// 
			this.txtTelefone.Location = new System.Drawing.Point(132, 88);
			this.txtTelefone.Mask = "(00) 00000-0000";
			this.txtTelefone.Name = "txtTelefone";
			this.txtTelefone.Size = new System.Drawing.Size(480, 27);
			this.txtTelefone.TabIndex = 20;
			// 
			// txtCpf
			// 
			this.txtCpf.Location = new System.Drawing.Point(132, 50);
			this.txtCpf.Mask = "000.000.000-00";
			this.txtCpf.Name = "txtCpf";
			this.txtCpf.Size = new System.Drawing.Size(480, 27);
			this.txtCpf.TabIndex = 19;
			// 
			// comboPlano
			// 
			this.comboPlano.FormattingEnabled = true;
			this.comboPlano.Items.AddRange(new object[] {
            "Mensal",
            "Trimestral",
            "Anual"});
			this.comboPlano.Location = new System.Drawing.Point(132, 136);
			this.comboPlano.Name = "comboPlano";
			this.comboPlano.Size = new System.Drawing.Size(121, 28);
			this.comboPlano.TabIndex = 16;
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label6.ForeColor = System.Drawing.Color.Silver;
			this.label6.Location = new System.Drawing.Point(12, 136);
			this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(53, 20);
			this.label6.TabIndex = 13;
			this.label6.Text = "Plano:";
			// 
			// BtnConfirmaCadastro
			// 
			this.BtnConfirmaCadastro.BackColor = System.Drawing.Color.Chartreuse;
			this.BtnConfirmaCadastro.FlatAppearance.BorderSize = 0;
			this.BtnConfirmaCadastro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.BtnConfirmaCadastro.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.BtnConfirmaCadastro.ForeColor = System.Drawing.Color.Black;
			this.BtnConfirmaCadastro.Image = global::SistemaCadastro.Properties.Resources.adicionar;
			this.BtnConfirmaCadastro.Location = new System.Drawing.Point(285, 173);
			this.BtnConfirmaCadastro.Name = "BtnConfirmaCadastro";
			this.BtnConfirmaCadastro.Size = new System.Drawing.Size(131, 49);
			this.BtnConfirmaCadastro.TabIndex = 13;
			this.BtnConfirmaCadastro.Text = "&Cadastrar";
			this.BtnConfirmaCadastro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.BtnConfirmaCadastro.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.BtnConfirmaCadastro.UseVisualStyleBackColor = false;
			this.BtnConfirmaCadastro.Click += new System.EventHandler(this.BtnConfirmaCadastro_Click);
			// 
			// txtNome
			// 
			this.txtNome.Font = new System.Drawing.Font("Segoe UI", 12F);
			this.txtNome.Location = new System.Drawing.Point(132, 9);
			this.txtNome.Margin = new System.Windows.Forms.Padding(10);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(480, 29);
			this.txtNome.TabIndex = 9;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label3.ForeColor = System.Drawing.Color.Silver;
			this.label3.Location = new System.Drawing.Point(12, 91);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(75, 20);
			this.label3.TabIndex = 8;
			this.label3.Text = "Telefone:";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label2.ForeColor = System.Drawing.Color.Silver;
			this.label2.Location = new System.Drawing.Point(12, 53);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(44, 20);
			this.label2.TabIndex = 7;
			this.label2.Text = "CPF:";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label4.ForeColor = System.Drawing.Color.Silver;
			this.label4.Location = new System.Drawing.Point(12, 12);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(55, 20);
			this.label4.TabIndex = 6;
			this.label4.Text = "Nome:";
			this.label4.Click += new System.EventHandler(this.label4_Click);
			// 
			// tabBuscar
			// 
			this.tabBuscar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.tabBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.tabBuscar.Controls.Add(this.btnAlterar);
			this.tabBuscar.Controls.Add(this.btnRemoveBanda);
			this.tabBuscar.Controls.Add(this.label5);
			this.tabBuscar.Controls.Add(this.txtBusca);
			this.tabBuscar.Controls.Add(this.dgAlunos);
			this.tabBuscar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tabBuscar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(234)))), ((int)(((byte)(234)))));
			this.tabBuscar.Location = new System.Drawing.Point(4, 25);
			this.tabBuscar.Name = "tabBuscar";
			this.tabBuscar.Padding = new System.Windows.Forms.Padding(3);
			this.tabBuscar.Size = new System.Drawing.Size(664, 249);
			this.tabBuscar.TabIndex = 1;
			this.tabBuscar.Text = "Buscar";
			// 
			// btnAlterar
			// 
			this.btnAlterar.BackColor = System.Drawing.Color.Chartreuse;
			this.btnAlterar.FlatAppearance.BorderSize = 0;
			this.btnAlterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAlterar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
			this.btnAlterar.ForeColor = System.Drawing.Color.Black;
			this.btnAlterar.Image = ((System.Drawing.Image)(resources.GetObject("btnAlterar.Image")));
			this.btnAlterar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnAlterar.Location = new System.Drawing.Point(482, 5);
			this.btnAlterar.Name = "btnAlterar";
			this.btnAlterar.Size = new System.Drawing.Size(112, 46);
			this.btnAlterar.TabIndex = 15;
			this.btnAlterar.Text = "Alterar";
			this.btnAlterar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnAlterar.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnAlterar.UseVisualStyleBackColor = false;
			this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click);
			// 
			// btnRemoveBanda
			// 
			this.btnRemoveBanda.BackColor = System.Drawing.Color.Chartreuse;
			this.btnRemoveBanda.FlatAppearance.BorderSize = 0;
			this.btnRemoveBanda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnRemoveBanda.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
			this.btnRemoveBanda.ForeColor = System.Drawing.Color.Black;
			this.btnRemoveBanda.Image = ((System.Drawing.Image)(resources.GetObject("btnRemoveBanda.Image")));
			this.btnRemoveBanda.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnRemoveBanda.Location = new System.Drawing.Point(363, 5);
			this.btnRemoveBanda.Name = "btnRemoveBanda";
			this.btnRemoveBanda.Size = new System.Drawing.Size(122, 46);
			this.btnRemoveBanda.TabIndex = 14;
			this.btnRemoveBanda.Text = "Remover";
			this.btnRemoveBanda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnRemoveBanda.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnRemoveBanda.UseVisualStyleBackColor = false;
			this.btnRemoveBanda.Click += new System.EventHandler(this.btnRemoveBanda_Click);
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(26, 13);
			this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(53, 20);
			this.label5.TabIndex = 2;
			this.label5.Text = "Nome:";
			// 
			// txtBusca
			// 
			this.txtBusca.BackColor = System.Drawing.SystemColors.ActiveBorder;
			this.txtBusca.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.txtBusca.Location = new System.Drawing.Point(82, 10);
			this.txtBusca.Margin = new System.Windows.Forms.Padding(2);
			this.txtBusca.Name = "txtBusca";
			this.txtBusca.Size = new System.Drawing.Size(261, 26);
			this.txtBusca.TabIndex = 1;
			this.txtBusca.TextChanged += new System.EventHandler(this.txtBusca_TextChanged);
			// 
			// dgAlunos
			// 
			this.dgAlunos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgAlunos.BackgroundColor = System.Drawing.Color.WhiteSmoke;
			this.dgAlunos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgAlunos.Location = new System.Drawing.Point(42, 55);
			this.dgAlunos.Margin = new System.Windows.Forms.Padding(2);
			this.dgAlunos.Name = "dgAlunos";
			this.dgAlunos.ReadOnly = true;
			this.dgAlunos.RowHeadersWidth = 51;
			this.dgAlunos.RowTemplate.Height = 29;
			this.dgAlunos.Size = new System.Drawing.Size(598, 189);
			this.dgAlunos.TabIndex = 0;
			// 
			// tabAlterar
			// 
			this.tabAlterar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
			this.tabAlterar.Controls.Add(this.cbAlteracomboPlano);
			this.tabAlterar.Controls.Add(this.txtAlteraTelefone);
			this.tabAlterar.Controls.Add(this.txtAlteraCpf);
			this.tabAlterar.Controls.Add(this.label7);
			this.tabAlterar.Controls.Add(this.txtAlteraNome);
			this.tabAlterar.Controls.Add(this.label8);
			this.tabAlterar.Controls.Add(this.label9);
			this.tabAlterar.Controls.Add(this.label10);
			this.tabAlterar.Controls.Add(this.btnConfirmaAlteracao);
			this.tabAlterar.ForeColor = System.Drawing.Color.Black;
			this.tabAlterar.Location = new System.Drawing.Point(4, 25);
			this.tabAlterar.Margin = new System.Windows.Forms.Padding(2);
			this.tabAlterar.Name = "tabAlterar";
			this.tabAlterar.Padding = new System.Windows.Forms.Padding(2);
			this.tabAlterar.Size = new System.Drawing.Size(664, 249);
			this.tabAlterar.TabIndex = 2;
			this.tabAlterar.Text = "Alterar";
			this.tabAlterar.UseWaitCursor = true;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label7.ForeColor = System.Drawing.Color.Silver;
			this.label7.Location = new System.Drawing.Point(8, 149);
			this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(53, 20);
			this.label7.TabIndex = 21;
			this.label7.Text = "Plano:";
			// 
			// txtAlteraNome
			// 
			this.txtAlteraNome.Font = new System.Drawing.Font("Segoe UI", 12F);
			this.txtAlteraNome.Location = new System.Drawing.Point(128, 22);
			this.txtAlteraNome.Name = "txtAlteraNome";
			this.txtAlteraNome.Size = new System.Drawing.Size(480, 29);
			this.txtAlteraNome.TabIndex = 17;
			this.txtAlteraNome.TextChanged += new System.EventHandler(this.txtAlteraNome_TextChanged);
			// 
			// label8
			// 
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label8.ForeColor = System.Drawing.Color.Silver;
			this.label8.Location = new System.Drawing.Point(8, 104);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(79, 20);
			this.label8.TabIndex = 16;
			this.label8.Text = "Telefone: ";
			// 
			// label9
			// 
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label9.ForeColor = System.Drawing.Color.Silver;
			this.label9.Location = new System.Drawing.Point(8, 66);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(44, 20);
			this.label9.TabIndex = 15;
			this.label9.Text = "CPF:";
			// 
			// label10
			// 
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
			this.label10.ForeColor = System.Drawing.Color.Silver;
			this.label10.Location = new System.Drawing.Point(8, 25);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(55, 20);
			this.label10.TabIndex = 14;
			this.label10.Text = "Nome:";
			// 
			// btnConfirmaAlteracao
			// 
			this.btnConfirmaAlteracao.BackColor = System.Drawing.Color.Chartreuse;
			this.btnConfirmaAlteracao.FlatAppearance.BorderSize = 0;
			this.btnConfirmaAlteracao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnConfirmaAlteracao.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
			this.btnConfirmaAlteracao.ForeColor = System.Drawing.Color.Black;
			this.btnConfirmaAlteracao.Image = ((System.Drawing.Image)(resources.GetObject("btnConfirmaAlteracao.Image")));
			this.btnConfirmaAlteracao.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnConfirmaAlteracao.Location = new System.Drawing.Point(292, 176);
			this.btnConfirmaAlteracao.Name = "btnConfirmaAlteracao";
			this.btnConfirmaAlteracao.Size = new System.Drawing.Size(131, 49);
			this.btnConfirmaAlteracao.TabIndex = 22;
			this.btnConfirmaAlteracao.Text = "Confirmar Alteração";
			this.btnConfirmaAlteracao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnConfirmaAlteracao.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
			this.btnConfirmaAlteracao.UseVisualStyleBackColor = false;
			this.btnConfirmaAlteracao.Click += new System.EventHandler(this.btnConfirmaAlteracao_Click);
			// 
			// lblMensagem
			// 
			this.lblMensagem.AutoSize = true;
			this.lblMensagem.ForeColor = System.Drawing.Color.Red;
			this.lblMensagem.Location = new System.Drawing.Point(544, 26);
			this.lblMensagem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblMensagem.Name = "lblMensagem";
			this.lblMensagem.Size = new System.Drawing.Size(0, 13);
			this.lblMensagem.TabIndex = 1;
			// 
			// button2
			// 
			this.button2.FlatAppearance.BorderSize = 0;
			this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
			this.button2.ForeColor = System.Drawing.Color.Chartreuse;
			this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.Location = new System.Drawing.Point(800, 25);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(25, 33);
			this.button2.TabIndex = 8;
			this.button2.Text = "X";
			this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.button2_Click);
			// 
			// txtAlteraCpf
			// 
			this.txtAlteraCpf.Location = new System.Drawing.Point(128, 64);
			this.txtAlteraCpf.Mask = "000.000.000-00";
			this.txtAlteraCpf.Name = "txtAlteraCpf";
			this.txtAlteraCpf.Size = new System.Drawing.Size(480, 22);
			this.txtAlteraCpf.TabIndex = 24;
			// 
			// txtAlteraTelefone
			// 
			this.txtAlteraTelefone.Location = new System.Drawing.Point(128, 102);
			this.txtAlteraTelefone.Mask = "(00) 00000-0000";
			this.txtAlteraTelefone.Name = "txtAlteraTelefone";
			this.txtAlteraTelefone.Size = new System.Drawing.Size(480, 22);
			this.txtAlteraTelefone.TabIndex = 25;
			// 
			// cbAlteracomboPlano
			// 
			this.cbAlteracomboPlano.FormattingEnabled = true;
			this.cbAlteracomboPlano.Items.AddRange(new object[] {
            "Mensal",
            "Trimestral",
            "Anual"});
			this.cbAlteracomboPlano.Location = new System.Drawing.Point(128, 145);
			this.cbAlteracomboPlano.Name = "cbAlteracomboPlano";
			this.cbAlteracomboPlano.Size = new System.Drawing.Size(121, 24);
			this.cbAlteracomboPlano.TabIndex = 26;
			// 
			// Sistema
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
			this.ClientSize = new System.Drawing.Size(827, 435);
			this.Controls.Add(this.lblMensagem);
			this.Controls.Add(this.tabControl1);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.panel4);
			this.Controls.Add(this.panel2);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "Sistema";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Form2";
			this.Load += new System.EventHandler(this.Sistema_Load);
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel4.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.tabControl1.ResumeLayout(false);
			this.tabCadastrar.ResumeLayout(false);
			this.tabCadastrar.PerformLayout();
			this.tabBuscar.ResumeLayout(false);
			this.tabBuscar.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.dgAlunos)).EndInit();
			this.tabAlterar.ResumeLayout(false);
			this.tabAlterar.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnCadastra;
        private System.Windows.Forms.Button btnBusca;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabCadastrar;
        private System.Windows.Forms.TabPage tabBuscar;
        private System.Windows.Forms.Button BtnConfirmaCadastro;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel marcador;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgAlunos;
        private System.Windows.Forms.Label lblMensagem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.Button btnRemoveBanda;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.TabPage tabAlterar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnConfirmaAlteracao;
        private System.Windows.Forms.TextBox txtAlteraNome;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox comboPlano;
        private System.Windows.Forms.MaskedTextBox txtTelefone;
        private System.Windows.Forms.MaskedTextBox txtCpf;
        private System.Windows.Forms.MaskedTextBox txtAlteraCpf;
        private System.Windows.Forms.ComboBox cbAlteracomboPlano;
        private System.Windows.Forms.MaskedTextBox txtAlteraTelefone;
    }
}