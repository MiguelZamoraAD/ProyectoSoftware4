using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Proyecto.Helpers;

namespace Proyecto
{
    public partial class TranslationProgressForm : Form
    {
        private BackgroundWorker _worker;
        private string _pdfPath;
        private string _outputPath;
        private string _sourceLang;
        private string _targetLang;

        private Label lblStatus;
        private ProgressBar progressBar;
        private Button btnCancel;

        public string ErrorMessage { get; private set; }
        public bool Success { get; private set; }

        public TranslationProgressForm(string pdfPath, string outputPath, string sourceLang = "es", string targetLang = "en")
        {
            _pdfPath = pdfPath;
            _outputPath = outputPath;
            _sourceLang = sourceLang;
            _targetLang = targetLang;

            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(400, 150);
            this.Text = "Traduciendo PDF";
            this.ControlBox = false;
            this.BackColor = Color.White;

            lblStatus = new Label
            {
                Text = "Traduciendo documento...",
                Location = new Point(20, 20),
                Size = new Size(360, 20),
                Font = new Font("Arial", 10, FontStyle.Regular)
            };

            progressBar = new ProgressBar
            {
                Style = ProgressBarStyle.Marquee,
                Location = new Point(20, 50),
                Size = new Size(360, 30)
            };

            btnCancel = new Button
            {
                Text = "Cancelar",
                Location = new Point(160, 90),
                Size = new Size(80, 30),
                Font = new Font("Arial", 9, FontStyle.Regular)
            };
            btnCancel.Click += BtnCancel_Click;

            this.Controls.Add(lblStatus);
            this.Controls.Add(progressBar);
            this.Controls.Add(btnCancel);
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (_worker != null && _worker.IsBusy)
            {
                _worker.CancelAsync();
            }
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        public void StartTranslation()
        {
            _worker = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = true
            };

            _worker.DoWork += Worker_DoWork;
            _worker.RunWorkerCompleted += Worker_RunWorkerCompleted;

            _worker.RunWorkerAsync();
        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                var translator = new PDFTranslator();

                // Traducir el PDF
                var translatedText = translator.TranslatePDFAsync(_pdfPath, _sourceLang, _targetLang).GetAwaiter().GetResult();

                if (((BackgroundWorker)sender).CancellationPending)
                {
                    e.Cancel = true;
                    return;
                }

                // Crear PDF traducido
                translator.CreateTranslatedPDF(_outputPath, translatedText, _pdfPath);

                e.Result = _outputPath;
            }
            catch (Exception ex)
            {
                e.Result = ex;
            }
        }

        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                this.DialogResult = DialogResult.Cancel;
            }
            else if (e.Error != null)
            {
                ErrorMessage = e.Error.Message;
                Success = false;
                this.DialogResult = DialogResult.Abort;
            }
            else if (e.Result is Exception ex)
            {
                ErrorMessage = ex.Message;
                Success = false;
                this.DialogResult = DialogResult.Abort;
            }
            else
            {
                Success = true;
                this.DialogResult = DialogResult.OK;
            }
            this.Close();
        }
    }
}