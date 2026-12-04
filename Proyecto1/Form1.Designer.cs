namespace Proyecto1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.ID = new System.Windows.Forms.Label();
            this.Nombre = new System.Windows.Forms.Label();
            this.Contenido = new System.Windows.Forms.Label();
            this.CostoUnitario = new System.Windows.Forms.Label();
            this.UnidadDeMedida = new System.Windows.Forms.Label();
            this.Presentacion = new System.Windows.Forms.Label();
            this.Laboratorio = new System.Windows.Forms.Label();
            this.textID = new System.Windows.Forms.TextBox();
            this.textNom = new System.Windows.Forms.TextBox();
            this.textCon = new System.Windows.Forms.TextBox();
            this.textCosUni = new System.Windows.Forms.TextBox();
            this.textUniM = new System.Windows.Forms.TextBox();
            this.textPre = new System.Windows.Forms.TextBox();
            this.comboLab = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.BNuevo = new System.Windows.Forms.Button();
            this.BGuardar = new System.Windows.Forms.Button();
            this.BModificar = new System.Windows.Forms.Button();
            this.BEliminar = new System.Windows.Forms.Button();
            this.BCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ID
            // 
            this.ID.AutoSize = true;
            this.ID.Location = new System.Drawing.Point(48, 27);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(20, 16);
            this.ID.TabIndex = 0;
            this.ID.Text = "ID";
            // 
            // Nombre
            // 
            this.Nombre.AutoSize = true;
            this.Nombre.Location = new System.Drawing.Point(48, 71);
            this.Nombre.Name = "Nombre";
            this.Nombre.Size = new System.Drawing.Size(56, 16);
            this.Nombre.TabIndex = 1;
            this.Nombre.Text = "Nombre";
            // 
            // Contenido
            // 
            this.Contenido.AutoSize = true;
            this.Contenido.Location = new System.Drawing.Point(48, 117);
            this.Contenido.Name = "Contenido";
            this.Contenido.Size = new System.Drawing.Size(68, 16);
            this.Contenido.TabIndex = 2;
            this.Contenido.Text = "Contenido";
            // 
            // CostoUnitario
            // 
            this.CostoUnitario.AutoSize = true;
            this.CostoUnitario.Location = new System.Drawing.Point(48, 162);
            this.CostoUnitario.Name = "CostoUnitario";
            this.CostoUnitario.Size = new System.Drawing.Size(91, 16);
            this.CostoUnitario.TabIndex = 3;
            this.CostoUnitario.Text = "Costo Unitario";
            // 
            // UnidadDeMedida
            // 
            this.UnidadDeMedida.AutoSize = true;
            this.UnidadDeMedida.Location = new System.Drawing.Point(559, 71);
            this.UnidadDeMedida.Name = "UnidadDeMedida";
            this.UnidadDeMedida.Size = new System.Drawing.Size(119, 16);
            this.UnidadDeMedida.TabIndex = 4;
            this.UnidadDeMedida.Text = "Unidad de Medida";
            // 
            // Presentacion
            // 
            this.Presentacion.AutoSize = true;
            this.Presentacion.Location = new System.Drawing.Point(559, 117);
            this.Presentacion.Name = "Presentacion";
            this.Presentacion.Size = new System.Drawing.Size(86, 16);
            this.Presentacion.TabIndex = 5;
            this.Presentacion.Text = "Presentacion";
            // 
            // Laboratorio
            // 
            this.Laboratorio.AutoSize = true;
            this.Laboratorio.Location = new System.Drawing.Point(559, 162);
            this.Laboratorio.Name = "Laboratorio";
            this.Laboratorio.Size = new System.Drawing.Size(76, 16);
            this.Laboratorio.TabIndex = 6;
            this.Laboratorio.Text = "Laboratorio";
            // 
            // textID
            // 
            this.textID.Location = new System.Drawing.Point(155, 21);
            this.textID.Name = "textID";
            this.textID.Size = new System.Drawing.Size(100, 22);
            this.textID.TabIndex = 7;
            this.textID.TextChanged += new System.EventHandler(this.textID_TextChanged);
            // 
            // textNom
            // 
            this.textNom.Location = new System.Drawing.Point(155, 65);
            this.textNom.Name = "textNom";
            this.textNom.Size = new System.Drawing.Size(366, 22);
            this.textNom.TabIndex = 8;
            this.textNom.TextChanged += new System.EventHandler(this.textNom_TextChanged);
            // 
            // textCon
            // 
            this.textCon.Location = new System.Drawing.Point(155, 111);
            this.textCon.Name = "textCon";
            this.textCon.Size = new System.Drawing.Size(366, 22);
            this.textCon.TabIndex = 9;
            this.textCon.TextChanged += new System.EventHandler(this.textCon_TextChanged);
            // 
            // textCosUni
            // 
            this.textCosUni.Location = new System.Drawing.Point(155, 156);
            this.textCosUni.Name = "textCosUni";
            this.textCosUni.Size = new System.Drawing.Size(366, 22);
            this.textCosUni.TabIndex = 10;
            this.textCosUni.TextChanged += new System.EventHandler(this.textCosUni_TextChanged);
            // 
            // textUniM
            // 
            this.textUniM.Location = new System.Drawing.Point(732, 68);
            this.textUniM.Name = "textUniM";
            this.textUniM.Size = new System.Drawing.Size(372, 22);
            this.textUniM.TabIndex = 11;
            this.textUniM.TextChanged += new System.EventHandler(this.textUniM_TextChanged);
            // 
            // textPre
            // 
            this.textPre.Location = new System.Drawing.Point(732, 111);
            this.textPre.Name = "textPre";
            this.textPre.Size = new System.Drawing.Size(372, 22);
            this.textPre.TabIndex = 12;
            this.textPre.TextChanged += new System.EventHandler(this.textPre_TextChanged);
            // 
            // comboLab
            // 
            this.comboLab.FormattingEnabled = true;
            this.comboLab.Location = new System.Drawing.Point(732, 156);
            this.comboLab.Name = "comboLab";
            this.comboLab.Size = new System.Drawing.Size(372, 24);
            this.comboLab.TabIndex = 13;
            this.comboLab.SelectedIndexChanged += new System.EventHandler(this.comboLab_SelectedIndexChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(51, 242);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1053, 246);
            this.dataGridView1.TabIndex = 14;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.DoubleClick += new System.EventHandler(this.dataGridView1_DoubleClick);
            // 
            // BNuevo
            // 
            this.BNuevo.Location = new System.Drawing.Point(104, 516);
            this.BNuevo.Name = "BNuevo";
            this.BNuevo.Size = new System.Drawing.Size(75, 23);
            this.BNuevo.TabIndex = 15;
            this.BNuevo.Text = "Nuevo";
            this.BNuevo.UseVisualStyleBackColor = true;
            this.BNuevo.Click += new System.EventHandler(this.BNuevo_Click);
            // 
            // BGuardar
            // 
            this.BGuardar.Location = new System.Drawing.Point(311, 516);
            this.BGuardar.Name = "BGuardar";
            this.BGuardar.Size = new System.Drawing.Size(75, 23);
            this.BGuardar.TabIndex = 16;
            this.BGuardar.Text = "Guardar";
            this.BGuardar.UseVisualStyleBackColor = true;
            this.BGuardar.Click += new System.EventHandler(this.BGuardar_Click);
            // 
            // BModificar
            // 
            this.BModificar.Location = new System.Drawing.Point(526, 516);
            this.BModificar.Name = "BModificar";
            this.BModificar.Size = new System.Drawing.Size(75, 23);
            this.BModificar.TabIndex = 17;
            this.BModificar.Text = "Modificar";
            this.BModificar.UseVisualStyleBackColor = true;
            this.BModificar.Click += new System.EventHandler(this.BModificar_Click);
            // 
            // BEliminar
            // 
            this.BEliminar.Location = new System.Drawing.Point(768, 514);
            this.BEliminar.Name = "BEliminar";
            this.BEliminar.Size = new System.Drawing.Size(75, 23);
            this.BEliminar.TabIndex = 18;
            this.BEliminar.Text = "Eliminar";
            this.BEliminar.UseVisualStyleBackColor = true;
            this.BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
            // 
            // BCancelar
            // 
            this.BCancelar.Location = new System.Drawing.Point(993, 514);
            this.BCancelar.Name = "BCancelar";
            this.BCancelar.Size = new System.Drawing.Size(75, 23);
            this.BCancelar.TabIndex = 19;
            this.BCancelar.Text = "Cancelar";
            this.BCancelar.UseVisualStyleBackColor = true;
            this.BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 603);
            this.Controls.Add(this.BCancelar);
            this.Controls.Add(this.BEliminar);
            this.Controls.Add(this.BModificar);
            this.Controls.Add(this.BGuardar);
            this.Controls.Add(this.BNuevo);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboLab);
            this.Controls.Add(this.textPre);
            this.Controls.Add(this.textUniM);
            this.Controls.Add(this.textCosUni);
            this.Controls.Add(this.textCon);
            this.Controls.Add(this.textNom);
            this.Controls.Add(this.textID);
            this.Controls.Add(this.Laboratorio);
            this.Controls.Add(this.Presentacion);
            this.Controls.Add(this.UnidadDeMedida);
            this.Controls.Add(this.CostoUnitario);
            this.Controls.Add(this.Contenido);
            this.Controls.Add(this.Nombre);
            this.Controls.Add(this.ID);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ID;
        private System.Windows.Forms.Label Nombre;
        private System.Windows.Forms.Label Contenido;
        private System.Windows.Forms.Label CostoUnitario;
        private System.Windows.Forms.Label UnidadDeMedida;
        private System.Windows.Forms.Label Presentacion;
        private System.Windows.Forms.Label Laboratorio;
        private System.Windows.Forms.TextBox textID;
        private System.Windows.Forms.TextBox textNom;
        private System.Windows.Forms.TextBox textCon;
        private System.Windows.Forms.TextBox textCosUni;
        private System.Windows.Forms.TextBox textUniM;
        private System.Windows.Forms.TextBox textPre;
        private System.Windows.Forms.ComboBox comboLab;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button BNuevo;
        private System.Windows.Forms.Button BGuardar;
        private System.Windows.Forms.Button BModificar;
        private System.Windows.Forms.Button BEliminar;
        private System.Windows.Forms.Button BCancelar;
    }
}

