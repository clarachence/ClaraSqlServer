namespace ClaraSqlServer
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
            CriarTabela = new Button();
            DeletarTabela = new Button();
            InserirItem = new Button();
            ApagarItem = new Button();
            AtualizaItem = new Button();
            PegarItens = new Button();
            Variaveis = new Button();
            SuspendLayout();
            // 
            // CriarTabela
            // 
            CriarTabela.Location = new Point(308, 32);
            CriarTabela.Name = "CriarTabela";
            CriarTabela.Size = new Size(153, 55);
            CriarTabela.TabIndex = 0;
            CriarTabela.Text = "Criar tabela";
            CriarTabela.UseVisualStyleBackColor = true;
            CriarTabela.Click += btnCriarTabela;
            // 
            // DeletarTabela
            // 
            DeletarTabela.Location = new Point(308, 93);
            DeletarTabela.Name = "DeletarTabela";
            DeletarTabela.Size = new Size(152, 47);
            DeletarTabela.TabIndex = 1;
            DeletarTabela.Text = "Deletar Tabela";
            DeletarTabela.UseVisualStyleBackColor = true;
            DeletarTabela.Click += btnDeletarTabela;
            // 
            // InserirItem
            // 
            InserirItem.Location = new Point(308, 146);
            InserirItem.Name = "InserirItem";
            InserirItem.Size = new Size(153, 41);
            InserirItem.TabIndex = 2;
            InserirItem.Text = "Inserir Item";
            InserirItem.UseVisualStyleBackColor = true;
            InserirItem.Click += btnInserirItem;
            // 
            // ApagarItem
            // 
            ApagarItem.Location = new Point(308, 193);
            ApagarItem.Name = "ApagarItem";
            ApagarItem.Size = new Size(153, 46);
            ApagarItem.TabIndex = 3;
            ApagarItem.Text = "Apagar Item";
            ApagarItem.UseVisualStyleBackColor = true;
            ApagarItem.Click += btnApagarItem;
            // 
            // AtualizaItem
            // 
            AtualizaItem.Location = new Point(308, 245);
            AtualizaItem.Name = "AtualizaItem";
            AtualizaItem.Size = new Size(153, 44);
            AtualizaItem.TabIndex = 4;
            AtualizaItem.Text = "Atualiza Item";
            AtualizaItem.UseVisualStyleBackColor = true;
            AtualizaItem.Click += btnAtualizaItem;
            // 
            // PegarItens
            // 
            PegarItens.Location = new Point(308, 295);
            PegarItens.Name = "PegarItens";
            PegarItens.Size = new Size(153, 52);
            PegarItens.TabIndex = 5;
            PegarItens.Text = "Pegar Itens";
            PegarItens.UseVisualStyleBackColor = true;
            PegarItens.Click += btnPegarItens;
            // 
            // Variaveis
            // 
            Variaveis.Location = new Point(308, 353);
            Variaveis.Name = "Variaveis";
            Variaveis.Size = new Size(156, 53);
            Variaveis.TabIndex = 6;
            Variaveis.Text = "Variaveis";
            Variaveis.UseVisualStyleBackColor = true;
            Variaveis.Click += btnVariaveis;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Variaveis);
            Controls.Add(PegarItens);
            Controls.Add(AtualizaItem);
            Controls.Add(ApagarItem);
            Controls.Add(InserirItem);
            Controls.Add(DeletarTabela);
            Controls.Add(CriarTabela);
            Name = "Form1";
            Text = "Form1";
            // A linha 'Load += Form1_Load' FOI REMOVIDA AQUI
            ResumeLayout(false);
        }

        #endregion

        private Button CriarTabela;
        private Button DeletarTabela;
        private Button InserirItem;
        private Button ApagarItem;
        private Button AtualizaItem;
        private Button PegarItens;
        private Button Variaveis;
    }
}