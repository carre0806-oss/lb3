namespace piloas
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
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label2 = new Label();
            button4 = new Button();
            dataGridView1 = new DataGridView();
            label3 = new Label();
            button5 = new Button();
            Nombre = new DataGridViewTextBoxColumn();
            Resolucion = new DataGridViewTextBoxColumn();
            Tamaño = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 55);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "nombre";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(155, 52);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.Location = new Point(318, 52);
            button1.Name = "button1";
            button1.Size = new Size(175, 34);
            button1.TabIndex = 2;
            button1.Text = "insertar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(318, 283);
            button2.Name = "button2";
            button2.Size = new Size(175, 29);
            button2.TabIndex = 4;
            button2.Text = "eliminar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(318, 127);
            button3.Name = "button3";
            button3.Size = new Size(175, 29);
            button3.TabIndex = 6;
            button3.Text = "Insertar medio";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(155, 129);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(155, 208);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 119);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 9;
            label2.Text = "Resolucion";
            label2.Click += label2_Click;
            // 
            // button4
            // 
            button4.Location = new Point(318, 208);
            button4.Name = "button4";
            button4.Size = new Size(175, 34);
            button4.TabIndex = 10;
            button4.Text = "Insertar al final";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Nombre, Resolucion, Tamaño });
            dataGridView1.Location = new Point(540, 52);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(422, 377);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 199);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 12;
            label3.Text = "Tamaño";
            // 
            // button5
            // 
            button5.Location = new Point(318, 350);
            button5.Name = "button5";
            button5.Size = new Size(175, 29);
            button5.TabIndex = 13;
            button5.Text = "Buscar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            Nombre.Width = 125;
            // 
            // Resolucion
            // 
            Resolucion.HeaderText = "Resolucion";
            Resolucion.MinimumWidth = 6;
            Resolucion.Name = "Resolucion";
            Resolucion.Width = 125;
            // 
            // Tamaño
            // 
            Tamaño.HeaderText = "Tamaño";
            Tamaño.MinimumWidth = 6;
            Tamaño.Name = "Tamaño";
            Tamaño.Width = 125;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(985, 492);
            Controls.Add(button5);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(button4);
            Controls.Add(label2);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label2;
        private Button button4;
        private DataGridView dataGridView1;
        private Label label3;
        private Button button5;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Resolucion;
        private DataGridViewTextBoxColumn Tamaño;
    }
}
