namespace ProcessMonitor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnSelectExecutable = new System.Windows.Forms.Button();
            this.btnSelectRunningProcess = new System.Windows.Forms.Button();
            this.lblProcessInfo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtArguments = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnToggleMonitoring = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSelectAutoStartApp = new System.Windows.Forms.Button();
            this.lblAutoStartAppInfo = new System.Windows.Forms.Label();
            this.btnClearAutoStartApp = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnExportLogs = new System.Windows.Forms.Button(); // ← CORRIGIDO
            this.SuspendLayout();
            // 
            // btnSelectExecutable
            // 
            this.btnSelectExecutable.Location = new System.Drawing.Point(12, 50);
            this.btnSelectExecutable.Name = "btnSelectExecutable";
            this.btnSelectExecutable.Size = new System.Drawing.Size(180, 30);
            this.btnSelectExecutable.TabIndex = 0;
            this.btnSelectExecutable.Text = "Selecionar Executável";
            this.btnSelectExecutable.UseVisualStyleBackColor = true;
            this.btnSelectExecutable.Click += new System.EventHandler(this.btnSelectExecutable_Click);
            // 
            // btnSelectRunningProcess
            // 
            this.btnSelectRunningProcess.Location = new System.Drawing.Point(198, 50);
            this.btnSelectRunningProcess.Name = "btnSelectRunningProcess";
            this.btnSelectRunningProcess.Size = new System.Drawing.Size(180, 30);
            this.btnSelectRunningProcess.TabIndex = 1;
            this.btnSelectRunningProcess.Text = "Procurar Processo em Execução";
            this.btnSelectRunningProcess.UseVisualStyleBackColor = true;
            this.btnSelectRunningProcess.Click += new System.EventHandler(this.btnSelectRunningProcess_Click);
            // 
            // lblProcessInfo
            // 
            this.lblProcessInfo.AutoSize = true;
            this.lblProcessInfo.Location = new System.Drawing.Point(12, 95);
            this.lblProcessInfo.Name = "lblProcessInfo";
            this.lblProcessInfo.Size = new System.Drawing.Size(143, 15);
            this.lblProcessInfo.TabIndex = 2;
            this.lblProcessInfo.Text = "Nenhum processo selecionado";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 125);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "Argumentos (opcional):";
            // 
            // txtArguments
            // 
            this.txtArguments.Location = new System.Drawing.Point(12, 143);
            this.txtArguments.Name = "txtArguments";
            this.txtArguments.Size = new System.Drawing.Size(366, 23);
            this.txtArguments.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblStatus.Location = new System.Drawing.Point(60, 180);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(45, 15);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Parado";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 15);
            this.label3.TabIndex = 6;
            this.label3.Text = "Status:";
            // 
            // btnToggleMonitoring
            // 
            this.btnToggleMonitoring.Location = new System.Drawing.Point(12, 205);
            this.btnToggleMonitoring.Name = "btnToggleMonitoring";
            this.btnToggleMonitoring.Size = new System.Drawing.Size(366, 30);
            this.btnToggleMonitoring.TabIndex = 7;
            this.btnToggleMonitoring.Text = "Iniciar Monitoramento";
            this.btnToggleMonitoring.UseVisualStyleBackColor = true;
            this.btnToggleMonitoring.Click += new System.EventHandler(this.btnToggleMonitoring_Click);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(12, 265);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(366, 150);
            this.txtLog.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 247);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(102, 15);
            this.label4.TabIndex = 9;
            this.label4.Text = "Log de Atividades:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 25);
            this.label2.TabIndex = 10;
            this.label2.Text = "Chrono";
            // 
            // btnSelectAutoStartApp
            // 
            this.btnSelectAutoStartApp.Location = new System.Drawing.Point(12, 250);
            this.btnSelectAutoStartApp.Name = "btnSelectAutoStartApp";
            this.btnSelectAutoStartApp.Size = new System.Drawing.Size(180, 30);
            this.btnSelectAutoStartApp.TabIndex = 11;
            this.btnSelectAutoStartApp.Text = "Selecionar Auto Início";
            this.btnSelectAutoStartApp.UseVisualStyleBackColor = true;
            this.btnSelectAutoStartApp.Click += new System.EventHandler(this.btnSelectAutoStartApp_Click);
            // 
            // lblAutoStartAppInfo
            // 
            this.lblAutoStartAppInfo.AutoSize = true;
            this.lblAutoStartAppInfo.Location = new System.Drawing.Point(12, 285);
            this.lblAutoStartAppInfo.Name = "lblAutoStartAppInfo";
            this.lblAutoStartAppInfo.Size = new System.Drawing.Size(143, 15);
            this.lblAutoStartAppInfo.TabIndex = 12;
            this.lblAutoStartAppInfo.Text = "Nenhum aplicativo selecionado";
            // 
            // btnClearAutoStartApp
            // 
            this.btnClearAutoStartApp.Location = new System.Drawing.Point(198, 250);
            this.btnClearAutoStartApp.Name = "btnClearAutoStartApp";
            this.btnClearAutoStartApp.Size = new System.Drawing.Size(80, 30);
            this.btnClearAutoStartApp.TabIndex = 13;
            this.btnClearAutoStartApp.Text = "Limpar";
            this.btnClearAutoStartApp.UseVisualStyleBackColor = true;
            this.btnClearAutoStartApp.Click += new System.EventHandler(this.btnClearAutoStartApp_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(210, 15);
            this.label5.TabIndex = 14;
            this.label5.Text = "Aplicativo para Início Automático:";
            // 
            // btnExportLogs
            // 
            this.btnExportLogs.Location = new System.Drawing.Point(284, 250); // ← POSIÇÃO CORRIGIDA
            this.btnExportLogs.Name = "btnExportLogs";
            this.btnExportLogs.Size = new System.Drawing.Size(94, 30); // ← TAMANHO CORRIGIDO
            this.btnExportLogs.TabIndex = 15;
            this.btnExportLogs.Text = "Exportar Logs";
            this.btnExportLogs.UseVisualStyleBackColor = true;
            this.btnExportLogs.Click += new System.EventHandler(this.btnExportLogs_Click); // ← EVENTO CORRETO
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(394, 431);
            this.Controls.Add(this.btnExportLogs);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnClearAutoStartApp);
            this.Controls.Add(this.lblAutoStartAppInfo);
            this.Controls.Add(this.btnSelectAutoStartApp);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnToggleMonitoring);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtArguments);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblProcessInfo);
            this.Controls.Add(this.btnSelectRunningProcess);
            this.Controls.Add(this.btnSelectExecutable);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Chrono";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnSelectExecutable;
        private Button btnSelectRunningProcess;
        private Label lblProcessInfo;
        private Label label1;
        private TextBox txtArguments;
        private Label lblStatus;
        private Label label3;
        private Button btnToggleMonitoring;
        private TextBox txtLog;
        private Label label4;
        private Label label2;
        private Button btnSelectAutoStartApp;
        private Label lblAutoStartAppInfo;
        private Button btnClearAutoStartApp;
        private Label label5;
        private Button btnExportLogs; // ← CORRIGIDO: Agora é Button, não object
    }
}