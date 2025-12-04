using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Text.Json;
using System.Reflection;
using Microsoft.Win32;
using System.Configuration;

#nullable disable

namespace ProcessMonitor
{
    public class Logger
{
    private string logDirectory;
    private string currentLogFile;
    private readonly object lockObject = new object();

    public Logger(string directory)
    {
        logDirectory = directory;
        InitializeLogDirectory();
    }

    private void InitializeLogDirectory()
    {
        if (!Directory.Exists(logDirectory))
        {
            Directory.CreateDirectory(logDirectory);
        }
        currentLogFile = Path.Combine(logDirectory, $"monitor_{DateTime.Now:yyyyMMdd}.log");
    }

    public void Log(string message)
    {
        lock (lockObject)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string logEntry = $"[{timestamp}] {message}";

                // Verificar se precisa criar novo arquivo para o dia
                string newLogFile = Path.Combine(logDirectory, $"monitor_{DateTime.Now:yyyyMMdd}.log");
                if (newLogFile != currentLogFile)
                {
                    currentLogFile = newLogFile;
                }

                File.AppendAllText(currentLogFile, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                // Falha silenciosa para não quebrar a aplicação
                Debug.WriteLine($"Erro ao escrever log: {ex.Message}");
            }
        }
    }

    public string[] GetLogFiles()
    {
        try
        {
            return Directory.GetFiles(logDirectory, "monitor_*.log");
        }
        catch
        {
            return new string[0];
        }
    }

    public string ReadLogFile(string filePath)
    {
        try
        {
            return File.ReadAllText(filePath);
        }
        catch
        {
            return string.Empty;
        }
    }
}
    public partial class Form1 : Form
    {
        private string processPath = "";
        private string processName = "";
        private string processArgs = "";
        private bool monitoring = false;
        private Process process = null;
        private Logger logger;
        private string autoStartAppPath = "";
        private string autoStartAppName = "";
        private Process autoStartProcess = null;
        private int processPid = 0;
        private CancellationTokenSource monitoringCts = null;
        private bool startWithWindows = false;
        private const string registryRunKey = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string appName = "Chrono";
        private bool isAutoStartMode = false;

        // Variáveis para System Tray
        private NotifyIcon trayIcon = null;
        private ContextMenuStrip trayMenu = null;

        public Form1()
        {
            InitializeComponent();

             InitializeLogger();
             

            // Verifica se foi iniciado automaticamente com Windows
            CheckAutoStartMode();

            ProcessCommandLineArgs();
            InitializeSystemTray();
            LoadConfig();
            UpdateProcessInfo();
            UpdateAutoStartAppInfo();

            // FORÇA INÍCIO DO MONITORAMENTO SE CONFIGURADO OU EM MODO AUTOSTART
            if ((monitoring && !string.IsNullOrEmpty(processPath)) || isAutoStartMode)
            {
                ForceStartMonitoring();
            }

            if (isAutoStartMode && this.WindowState != FormWindowState.Minimized)
            {
                this.WindowState = FormWindowState.Minimized;
                this.Hide();
            }
        }

        private void InitializeLogger()
{
    string logDirectory = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "Logs");
    logger = new Logger(logDirectory);
}

        private void LoadDefaultMonitoringSettings()
        {
            // Carrega configurações padrão para o modo autostart
            monitoring = true;
            processPath = ConfigurationManager.AppSettings["DefaultProcessPath"];

        }
        private void CheckAutoStartMode()
        {
            // Verifica se foi iniciado com argumentos de inicialização automática
            var args = Environment.GetCommandLineArgs();
            foreach (var arg in args)
            {
                if (arg.Equals("/minimized", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("-minimized", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("/autostart", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("-autostart", StringComparison.OrdinalIgnoreCase))
                {
                    isAutoStartMode = true;
                    break;
                }
            }
        }

        private void ForceStartMonitoring()
        {
            // Método DIRETO para iniciar monitoramento sem passar pelo toggle
            monitoring = true; // Garante que está monitorando
            btnToggleMonitoring.Text = "Parar Monitoramento";
            lblStatus.Text = "Monitorando";

            LogMessage("INICIANDO MONITORAMENTO AUTOMÁTICO...");

            // Inicia imediatamente o monitoramento
            StartMonitoring();

            // Verifica se o processo já está em execução
            Task.Delay(2000).ContinueWith(t =>
            {
                Invoke((Action)(() =>
                {
                    bool isRunning = false;

                    if (processPid > 0)
                    {
                        isRunning = IsProcessRunning(processPid);
                    }
                    else if (!string.IsNullOrEmpty(processName))
                    {
                        isRunning = IsProcessRunningByName(processName);
                    }

                    if (!isRunning)
                    {
                        LogMessage("Processo alvo não está em execução. Iniciando...");
                        StartProcess();
                    }
                    else
                    {
                        LogMessage($"Processo {processName} já está em execução. Monitorando...");
                    }
                }));
            });
        }

        private string GetConfigPath()
        {
            string appDirectory = Path.GetDirectoryName(Application.ExecutablePath);
            return Path.Combine(appDirectory, "monitor_config.json");
        }

        private void ProcessCommandLineArgs()
        {
            var args = Environment.GetCommandLineArgs();

            foreach (var arg in args)
            {
                if (arg.Equals("/minimized", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("-minimized", StringComparison.OrdinalIgnoreCase))
                {
                    this.WindowState = FormWindowState.Minimized;
                    this.Hide();
                }
            }
        }

        private void ConfigureAutoStart()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(registryRunKey, true))
                {
                    if (key == null) return;

                    var executablePath = $"\"{Application.ExecutablePath}\" /minimized /autostart";

                    if (startWithWindows)
                    {
                        key.SetValue(appName, executablePath);
                        LogMessage("Configurado para iniciar com Windows");
                    }
                    else
                    {
                        if (key.GetValue(appName) != null)
                        {
                            key.DeleteValue(appName);
                            LogMessage("Removido início automático com Windows");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Erro ao configurar início automático: {ex.Message}");
            }
        }

        private bool IsAutoStartEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(registryRunKey, false))
                {
                    return key?.GetValue(appName) != null;
                }
            }
            catch
            {
                return false;
            }
        }

       private void InitializeSystemTray()
{
    trayMenu = new ContextMenuStrip();

    var autoStartItem = new ToolStripMenuItem("Iniciar com Windows");
    autoStartItem.CheckOnClick = true;
    autoStartItem.Checked = startWithWindows; 
    autoStartItem.Click += (s, e) =>
    {
        startWithWindows = autoStartItem.Checked;
        SaveConfig();
        
        if (startWithWindows)
            LogMessage("Configurado para iniciar com Windows");
        else
            LogMessage("Removido início automático com Windows");
    };

    // Adicionar item de exportação de logs
    var exportLogsItem = new ToolStripMenuItem("Exportar Logs");
    exportLogsItem.Click += (s, e) => ExportLogs();

    trayMenu.Items.Add(autoStartItem);
    trayMenu.Items.Add(new ToolStripSeparator());
    trayMenu.Items.Add(exportLogsItem); // ← ADICIONE ESTA LINHA
    trayMenu.Items.Add(new ToolStripSeparator());
    trayMenu.Items.Add("Mostrar", null, (s, e) => ShowForm());
    trayMenu.Items.Add("Ocultar", null, (s, e) => HideForm());
    trayMenu.Items.Add("Sair", null, (s, e) => ExitApplication());

    trayIcon = new NotifyIcon();
    trayIcon.Text = "Chrono";
    trayIcon.Icon = SystemIcons.Application;
    trayIcon.ContextMenuStrip = trayMenu;
    trayIcon.Visible = true;

    trayIcon.DoubleClick += (s, e) => ToggleFormVisibility();
    trayIcon.MouseClick += TrayIcon_MouseClick;
}

        private void TrayIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ToggleFormVisibility();
            }
        }

        private void ToggleFormVisibility()
        {
            if (this.Visible)
                HideForm();
            else
                ShowForm();
        }

        private void ShowForm()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            this.BringToFront();
        }

        private void HideForm()
        {
            this.Hide();
            this.ShowInTaskbar = false;
        }

        private void ExitApplication()
        {
            StopMonitoring();
            trayIcon.Visible = false;
            Application.Exit();
        }

        private void btnSelectExecutable_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Executáveis (*.exe)|*.exe|Todos os arquivos (*.*)|*.*";
                openFileDialog.Title = "Selecione o executável";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    processPath = openFileDialog.FileName;
                    processName = Path.GetFileName(processPath);
                    processPid = 0;
                    SaveConfig();
                    UpdateProcessInfo();
                    LogMessage($"Executável selecionado: {processName}");
                }
            }
        }

        private void btnSelectRunningProcess_Click(object sender, EventArgs e)
        {
            ProcessSelectionDialog dialog = new ProcessSelectionDialog();
            if (dialog.ShowDialog() == DialogResult.OK && dialog.SelectedProcess != null)
            {
                var proc = dialog.SelectedProcess;
                try
                {
                    processPath = proc.MainModule.FileName;
                    processName = proc.ProcessName;
                    processPid = proc.Id;
                    SaveConfig();
                    UpdateProcessInfo();
                    LogMessage($"Processo selecionado: {processName} (PID: {processPid})");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao acessar processo: {ex.Message}", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSelectAutoStartApp_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Executáveis (*.exe)|*.exe|Todos os arquivos (*.*)|*.*";
                openFileDialog.Title = "Selecione o aplicativo para iniciar automaticamente";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    autoStartAppPath = openFileDialog.FileName;
                    autoStartAppName = Path.GetFileName(autoStartAppPath);
                    SaveConfig();
                    UpdateAutoStartAppInfo();
                    LogMessage($"Aplicativo automático selecionado: {autoStartAppName}");
                }
            }
        }

        private void btnClearAutoStartApp_Click(object sender, EventArgs e)
        {
            autoStartAppPath = "";
            autoStartAppName = "";
            SaveConfig();
            UpdateAutoStartAppInfo();
            LogMessage("Aplicativo automático removido");
        }

        private void UpdateProcessInfo()
        {
            if (!string.IsNullOrEmpty(processPath))
            {
                lblProcessInfo.Text = Path.GetFileName(processPath);
                if (processPid > 0)
                {
                    lblProcessInfo.Text += $" (PID: {processPid})";
                }
                lblProcessInfo.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                lblProcessInfo.Text = "Nenhum processo selecionado";
                lblProcessInfo.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void UpdateAutoStartAppInfo()
        {
            if (!string.IsNullOrEmpty(autoStartAppPath))
            {
                lblAutoStartAppInfo.Text = Path.GetFileName(autoStartAppPath);
                lblAutoStartAppInfo.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                lblAutoStartAppInfo.Text = "Nenhum aplicativo selecionado";
                lblAutoStartAppInfo.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void btnToggleMonitoring_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(processPath))
            {
                MessageBox.Show("Selecione um processo primeiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            processArgs = txtArguments.Text.Trim();
            SaveConfig();
            ToggleMonitoring();
        }

        private void ToggleMonitoring()
        {
            monitoring = !monitoring;

            if (monitoring)
            {
                btnToggleMonitoring.Text = "Parar Monitoramento";
                lblStatus.Text = "Monitorando";
                StartMonitoring();
                LogMessage("Monitoramento iniciado");
            }
            else
            {
                btnToggleMonitoring.Text = "Iniciar Monitoramento";
                lblStatus.Text = "Parado";
                StopMonitoring();
                LogMessage("Monitoramento parado");
            }

            SaveConfig();
        }

        private void StartMonitoring()
        {
            if (monitoringCts != null && !monitoringCts.IsCancellationRequested)
            {
                monitoringCts.Cancel();
            }

            monitoringCts = new CancellationTokenSource();
            Task.Run(() => MonitorProcess(monitoringCts.Token));
        }

        private void StopMonitoring()
        {
            monitoringCts?.Cancel();
            monitoring = false;
        }

        private async Task MonitorProcess(CancellationToken cancellationToken)
        {
            LogMessage("Sistema de monitoramento ATIVADO");

            while (monitoring && !cancellationToken.IsCancellationRequested)
            {
                try
                {
                    bool processRunning = false;

                    if (processPid > 0)
                    {
                        processRunning = IsProcessRunning(processPid);
                    }
                    else
                    {
                        processRunning = IsProcessRunningByName(processName);
                    }

                    if (!processRunning)
                    {
                        Invoke((Action)(() =>
                        {
                            LogMessage($"⚠️ Processo {processName} parou. Reiniciando...");
                            StartProcess();
                        }));
                    }

                    await Task.Delay(3000, cancellationToken); // Verifica a cada 3 segundos
                }
                catch (OperationCanceledException)
                {
                    // Monitoramento foi cancelado, sair normalmente
                    break;
                }
                catch (Exception ex)
                {
                    Invoke((Action)(() => LogMessage($"Erro no monitoramento: {ex.Message}")));
                    await Task.Delay(5000, cancellationToken);
                }
            }

            LogMessage("Sistema de monitoramento PARADO");
        }

        private void StartProcess()
        {
            try
            {
                if (processPid > 0 && IsProcessRunning(processPid))
                {
                    TerminateProcess(processPid);
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = processPath,
                    Arguments = processArgs,
                    UseShellExecute = true
                };

                process = Process.Start(startInfo);
                if (process != null)
                {
                    processPid = process.Id;

                    Invoke((Action)(() =>
                    {
                        LogMessage($"✅ Processo iniciado (PID: {processPid})");
                        lblStatus.Text = $"Executando (PID: {processPid})";
                        UpdateProcessInfo();

                        trayIcon.Text = $"Monitor de Processos - Executando {processName} (PID: {processPid})";
                    }));
                }
                else
                {
                    Invoke((Action)(() =>
                    {
                        LogMessage("❌ Erro: Falha ao iniciar processo");
                        lblStatus.Text = "Erro";
                        trayIcon.Text = "Monitor de Processos - Erro";
                    }));
                }
            }
            catch (Exception ex)
            {
                Invoke((Action)(() =>
                {
                    LogMessage($"❌ Erro ao iniciar processo: {ex.Message}");
                    lblStatus.Text = "Erro";
                    trayIcon.Text = "Monitor de Processos - Erro";
                }));
            }
        }

        private void StartAutoStartApp()
        {
            if (string.IsNullOrEmpty(autoStartAppPath) || !File.Exists(autoStartAppPath))
            {
                LogMessage("Nenhum aplicativo válido configurado para início automático");
                return;
            }

            try
            {
                string appNameWithoutExt = Path.GetFileNameWithoutExtension(autoStartAppPath);
                if (Process.GetProcessesByName(appNameWithoutExt).Length > 0)
                {
                    LogMessage($"Aplicativo {autoStartAppName} já está em execução");
                    return;
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = autoStartAppPath,
                    UseShellExecute = true,
                    WindowStyle = ProcessWindowStyle.Normal
                };

                autoStartProcess = Process.Start(startInfo);

                if (autoStartProcess != null)
                {
                    LogMessage($"✅ Aplicativo automático iniciado: {autoStartAppName}");
                }
                else
                {
                    LogMessage($"❌ Falha ao iniciar aplicativo automático: {autoStartAppName}");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"❌ Erro ao iniciar aplicativo automático: {ex.Message}");
            }
        }

        private bool IsProcessRunning(int pid)
        {
            try
            {
                Process process = Process.GetProcessById(pid);
                return !process.HasExited;
            }
            catch
            {
                return false;
            }
        }

        private bool IsProcessRunningByName(string name)
        {
            try
            {
                return Process.GetProcessesByName(Path.GetFileNameWithoutExtension(name)).Length > 0;
            }
            catch
            {
                return false;
            }
        }

        private void TerminateProcess(int pid)
        {
            try
            {
                Process process = Process.GetProcessById(pid);
                process.CloseMainWindow();

                if (!process.WaitForExit(3000))
                {
                    process.Kill();
                    process.WaitForExit();
                }
            }
            catch
            {
                // Ignora erros ao terminar processo
            }
            finally
            {
                processPid = 0;
                Invoke((Action)(UpdateProcessInfo));
            }
        }

        private void LogMessage(string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logEntry = $"[{timestamp}] {message}\r\n";

            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action<string>(LogMessage), message);
            }
            else
            {
                txtLog.AppendText(logEntry);
                txtLog.ScrollToCaret();
            }

            // Registrar também no sistema de arquivos
            logger?.Log(message);
        }
        private void ExportLogs()
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Arquivos de Log (*.log)|*.log|Arquivos de Texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                saveFileDialog.Title = "Exportar Logs";
                saveFileDialog.FileName = $"process_monitor_log_{DateTime.Now:yyyyMMdd_HHmmss}.log";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Exportar logs atuais da textbox
                        File.WriteAllText(saveFileDialog.FileName, txtLog.Text);
                        LogMessage($"Logs exportados para: {saveFileDialog.FileName}");

                        MessageBox.Show($"Logs exportados com sucesso para:\n{saveFileDialog.FileName}",
                            "Exportação Concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Erro ao exportar logs: {ex.Message}");
                        MessageBox.Show($"Erro ao exportar logs: {ex.Message}",
                            "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
private void btnExportLogs_Click(object sender, EventArgs e)
{
    ExportLogs();
}

        private void SaveConfig()
        {
            try
            {
                var config = new ConfigModel(processPath, processName, processArgs,
                                           monitoring, startWithWindows,
                                           autoStartAppPath, autoStartAppName);

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(config, options);

                File.WriteAllText(GetConfigPath(), json);
                ConfigureAutoStart();
            }
            catch (Exception ex)
            {
                LogMessage($"Erro ao salvar configuração: {ex.Message}");
            }
        }

        private void LoadConfig()
        {
            string configPath = GetConfigPath();

            if (File.Exists(configPath))
            {
                try
                {
                    string json = File.ReadAllText(configPath);
                    var config = JsonSerializer.Deserialize<ConfigModel>(json);

                    if (config != null)
                    {
                        processPath = config.ProcessPath;
                        processName = config.ProcessName;
                        processArgs = config.ProcessArgs;
                        monitoring = config.Monitoring;
                        startWithWindows = config.StartWithWindows; // ← CARREGA A CONFIGURAÇÃO
                        autoStartAppPath = config.AutoStartAppPath;
                        autoStartAppName = config.AutoStartAppName;

                        txtArguments.Text = processArgs;
                        UpdateProcessInfo();
                        UpdateAutoStartAppInfo();

                        // Configura início automático baseado no estado carregado
                        if (startWithWindows && !IsAutoStartEnabled())
                        {
                            ConfigureAutoStart();
                        }
                        else if (!startWithWindows && IsAutoStartEnabled())
                        {
                            // Remove se estiver marcado para não iniciar mas ainda está no registro
                            ConfigureAutoStart();
                        }

                        // ... resto do código
                    }
                }
                catch (Exception ex)
                {
                    LogMessage($"Erro ao carregar configuração: {ex.Message}");
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideForm();
            }
            else
            {
                StopMonitoring();
                monitoring = false;

                if (processPid > 0 && IsProcessRunning(processPid))
                {
                    TerminateProcess(processPid);
                }

                SaveConfig();
                trayIcon.Visible = false;
            }
        }

        private class ConfigModel
        {
            public string ProcessPath { get; set; } = "";
            public string ProcessName { get; set; } = "";
            public string ProcessArgs { get; set; } = "";
            public bool Monitoring { get; set; } = false;
            public bool StartWithWindows { get; set; } = false;
            public string AutoStartAppPath { get; set; } = "";
            public string AutoStartAppName { get; set; } = "";

            public ConfigModel() { }

            public ConfigModel(string processPath, string processName, string processArgs,
                              bool monitoring, bool startWithWindows,
                              string autoStartAppPath = "", string autoStartAppName = "")
            {
                ProcessPath = processPath;
                ProcessName = processName;
                ProcessArgs = processArgs;
                Monitoring = monitoring;
                StartWithWindows = startWithWindows;
                AutoStartAppPath = autoStartAppPath;
                AutoStartAppName = autoStartAppName;
            }
        }
    }

    public class ProcessSelectionDialog : Form
    {
        public Process SelectedProcess { get; private set; } = null;
        private ListView lvProcesses = null;
        private ColumnHeader columnHeader1 = null;
        private ColumnHeader columnHeader2 = null;
        private ColumnHeader columnHeader3 = null;
        private Button btnSelect = null;
        private Button btnCancel = null;

        public ProcessSelectionDialog()
        {
            InitializeComponent();
            LoadProcesses();
        }

        private void InitializeComponent()
        {
            this.lvProcesses = new ListView();
            this.columnHeader1 = new ColumnHeader();
            this.columnHeader2 = new ColumnHeader();
            this.columnHeader3 = new ColumnHeader();
            this.btnSelect = new Button();
            this.btnCancel = new Button();
            this.SuspendLayout();
            
            this.lvProcesses.Columns.AddRange(new ColumnHeader[] {
                this.columnHeader1, this.columnHeader2, this.columnHeader3});
            this.lvProcesses.FullRowSelect = true;
            this.lvProcesses.Location = new Point(12, 12);
            this.lvProcesses.Size = new Size(560, 350);
            this.lvProcesses.View = View.Details;
            this.lvProcesses.DoubleClick += new EventHandler(this.lvProcesses_DoubleClick);
            
            this.columnHeader1.Text = "PID"; this.columnHeader1.Width = 80;
            this.columnHeader2.Text = "Nome"; this.columnHeader2.Width = 150;
            this.columnHeader3.Text = "Caminho"; this.columnHeader3.Width = 300;
            
            this.btnSelect.Location = new Point(416, 368); this.btnSelect.Size = new Size(75, 23);
            this.btnSelect.Text = "Selecionar"; this.btnSelect.Click += new EventHandler(this.btnSelect_Click);
            
            this.btnCancel.Location = new Point(497, 368); this.btnCancel.Size = new Size(75, 23);
            this.btnCancel.Text = "Cancelar"; this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
            
            this.ClientSize = new Size(584, 401);
            this.Controls.Add(this.btnCancel); this.Controls.Add(this.btnSelect); this.Controls.Add(this.lvProcesses);
            this.FormBorderStyle = FormBorderStyle.FixedDialog; this.MaximizeBox = false; this.MinimizeBox = false;
            this.Name = "ProcessSelectionDialog"; this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Selecionar Processo"; this.ResumeLayout(false);
        }

        private void LoadProcesses()
        {
            try
            {
                var processes = Process.GetProcesses()
                    .Where(p => { try { return !string.IsNullOrEmpty(p.MainModule?.FileName); } catch { return false; } })
                    .OrderBy(p => p.ProcessName).ToList();

                foreach (var process in processes)
                {
                    try
                    {
                        ListViewItem item = new ListViewItem(process.Id.ToString());
                        item.SubItems.Add(process.ProcessName);
                        item.SubItems.Add(process.MainModule?.FileName ?? "N/A");
                        item.Tag = process;
                        lvProcesses.Items.Add(item);
                    }
                    catch { /* Ignora processos inacessíveis */ }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar processos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (lvProcesses.SelectedItems.Count > 0)
            {
                SelectedProcess = lvProcesses.SelectedItems[0].Tag as Process;
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void lvProcesses_DoubleClick(object sender, EventArgs e)
        {
            btnSelect_Click(sender, e);
        }
    }
}