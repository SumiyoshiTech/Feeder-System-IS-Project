using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SomiodWebApplication.Helpers;
using SomiodWebApplication.Requests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Schema;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Somiod
{
    public partial class Dispensador : Form
    {
        MqttClient mClient;
        string[] mStrTopicsInfo = { "SubBowl", "SubPlate"};

        private System.Windows.Forms.Timer updateTimer;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(
        IntPtr hWnd, int msg, IntPtr w, IntPtr l);

        private const int PBM_SETSTATE = 0x0410;
        private const int PBST_NORMAL = 0x0001;  // Verde
        private const int PBST_ERROR = 0x0002;  // Vermelho
        private const int PBST_PAUSED = 0x0003;  // Amarelo/Laranja

        private int currentQuantity = 0;  // Valor atual da ração
        private readonly object quantityLock = new object();

        /// <summary>
        /// Change this code here is the api somiod link changes
        /// </summary>
        private readonly string somiodApiUrl = "http://localhost:62999/api/somiod";
        //private readonly string myNotificationEndpoint = "http://localhost:62999/api/somiod/notifications";

        private readonly int maximumFeederCapacity = 200; // Capacidade máxima do prato em gramas


        public Dispensador()
        {
            InitializeComponent();
            InitializeCustomComponents();
            SetupProgressBar();
        }

        // Simple MQTT message handler
        /// <summary>
        /// This takes cares of mqtt msg
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MClient_MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            try
            {
                string payload = Encoding.UTF8.GetString(e.Message);

                ValidateQuantityXml(payload);

                // Parse XML:
                var xml = System.Xml.Linq.XElement.Parse(payload);
                int quantity = int.Parse(xml.Value);

                lock (quantityLock)
                {
                    currentQuantity = Math.Max(0, currentQuantity - quantity);
                }

                // Atualiza UI no thread do WinForms
                this.BeginInvoke((Action)(() =>
                {
                    int atual = int.Parse(richTextBoxQuantidade.Text);
                    int quantidadeNoPrato = int.Parse(textBoxQuantidadeDeComidaNoPrato.Text);
                    richTextBoxQuantidade.Text = (atual - quantity).ToString();
                    if (atual - quantity < 0)
                    {
                        richTextBoxQuantidade.Text = "0";
                        quantity=quantity - (quantity - atual);
                    }
                    textBoxUltimaQuantidade.Text =quantity.ToString();
                    textBoxQuantidadeDeComidaNoPrato.Text = (quantidadeNoPrato+quantity).ToString();
                    richTextBoxStatusMessages.AppendText($"Quantidade dispensada {quantity}\n");
                }));

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar MQTT: {ex.Message}");
            }
        }
        /// <summary>
        /// This initializes the custom components
        /// </summary>
        private void InitializeCustomComponents()
        {
            // Configurar o Timer para atualização dinâmica
            updateTimer = new System.Windows.Forms.Timer();
            updateTimer.Interval = 100; // Atualiza a cada 100ms
            updateTimer.Tick += UpdateProgressFromTextBoxes;
            updateTimer.Start();

            // Configurar validação nas TextBoxs
            richTextBoxQuantidade.KeyPress += TextBoxNumeric_KeyPress;
            richTextBoxQuantidadeMaxima.KeyPress += TextBoxNumeric_KeyPress;

            // Adicionar labels para melhor UX
        }

        private void ValidateQuantityXml(string xml)
        {
            var schemas = new XmlSchemaSet();
            schemas.Add("", "quantity.xsd"); // ficheiro XSD

            var doc = XDocument.Parse(xml);
            doc.Validate(schemas, (o, e) =>
            {
                throw new Exception($"Erro de validação XSD: {e.Message}");
            });
        }


        /// <summary>
        /// This setup the progress bar
        /// </summary>
        private void SetupProgressBar()
        {
            progressBarDispensador.Minimum = 0;
            progressBarDispensador.Value = 0;
            progressBarDispensador.Style = ProgressBarStyle.Continuous;

            labelStatus.Text = "Aguardando valores...";
            labelStatus.ForeColor = Color.Gray;
        }

        /// <summary>
        /// Creates a subscription if it doesnt exist
        /// </summary>
        /// <param name="path"></param>
        /// <param name="subName"></param>
        /// <returns></returns>
        private async Task CreateSubscriptionIfNotExists(string path, string subName)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    // endpoint: /{app}/{container}/subs
                    string url = $"{somiodApiUrl}/{path}/subs";

                    var subRequest = new SubscriptionRequest
                    {
                        ResType = "subscription",
                        ResourceName = subName,
                        Evt = 1, // evento genérico (content-instance criado)
                        Endpoint = "mqtt://127.0.0.1:1883"
                    };

                    string json = JsonConvert.SerializeObject(subRequest);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);

                    
                    if (response.IsSuccessStatusCode ||
                        response.StatusCode == HttpStatusCode.Conflict)
                        return;

                    
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"{response.StatusCode}: {error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erro ao criar subscription '{subName}':\n{ex.Message}",
                    "SOMIOD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        /// <summary>
        /// Updates the progress of the text boxes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UpdateProgressFromTextBoxes(object sender, EventArgs e)
        {
            int atual;
            int maximo;

            if (!int.TryParse(richTextBoxQuantidadeMaxima.Text, out maximo) || maximo <= 0)
            {
                progressBarDispensador.Value = 0;
                labelStatus.Text = "Capacidade máxima inválida";
                labelStatus.ForeColor = Color.Red;
                return;
            }

            lock (quantityLock)
            {
                atual = currentQuantity;
            }

            // Limitar o valor atual ao máximo
            atual = Math.Min(atual, maximo);

            progressBarDispensador.Maximum = maximo;
            progressBarDispensador.Value = atual;

            richTextBoxQuantidade.Text = atual.ToString();

            UpdateStatus(atual, maximo);
        }

        /// <summary>
        /// Updates the status
        /// </summary>
        /// <param name="atual"></param>
        /// <param name="maximo"></param>
        private void UpdateStatus(int atual, int maximo)
        {
            int percentagem = (int)((double)atual / maximo * 100);
            labelStatus.Text = $"Nível: {atual}/{maximo} ({percentagem}% cheio)";

            if (percentagem < 30)
            {
                SendMessage(progressBarDispensador.Handle, PBM_SETSTATE,
                    (IntPtr)PBST_ERROR, IntPtr.Zero);

                labelStatus.ForeColor = Color.Red;
            }
            else if (percentagem < 70)
            {
                SendMessage(progressBarDispensador.Handle, PBM_SETSTATE,
                    (IntPtr)PBST_PAUSED, IntPtr.Zero);

                labelStatus.ForeColor = Color.Orange;
            }
            else
            {
                SendMessage(progressBarDispensador.Handle, PBM_SETSTATE,
                    (IntPtr)PBST_NORMAL, IntPtr.Zero);

                labelStatus.ForeColor = Color.Green;
            }
        }

        
        /// <summary>
        /// Handles the <see cref="System.Windows.Forms.Control.KeyPress"/> event to restrict input to numeric digits
        /// and control keys.
        /// </summary>
        /// <remarks>This method suppresses any key press that is not a numeric digit or a control key
        /// (such as Backspace or Delete), preventing non-numeric input in the associated text box.</remarks>
        /// <param name="sender">The source of the event, typically a <see cref="System.Windows.Forms.TextBox"/> control.</param>
        /// <param name="e">A <see cref="System.Windows.Forms.KeyPressEventArgs"/> that contains the event data, including the key
        /// pressed.</param>
        private void TextBoxNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir apenas números, backspace e delete
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

       

        // Limpar recursos quando o formulário fechar
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (updateTimer != null)
            {
                updateTimer.Stop();
                updateTimer.Dispose();
            }
            base.OnFormClosing(e);
        }

        private async void Dispensador_Load(object sender, EventArgs e)
        {
            SetupProgressBar();
            InitializeCustomComponents();

            currentQuantity = maximumFeederCapacity; //
            richTextBoxQuantidadeMaxima.Text = maximumFeederCapacity.ToString();
            richTextBoxQuantidade.Text = currentQuantity.ToString();
            textBoxQuantidadeDeComidaNoPrato.Text = "0";

            mClient = new MqttClient("127.0.0.1");
            mClient.MqttMsgPublishReceived += MClient_MqttMsgPublishReceived;
            mClient.Connect(Guid.NewGuid().ToString());


            await BootstrapSomiodAsync();

            
            string topic = "api/somiod/PetFeederSystem/DispenserStatus";

            mClient.Subscribe(
                new[] { topic },
                new[] { MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE }
            );
        }

        private void Dispensador_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (mClient.IsConnected)
            {
                mClient.Unsubscribe(new[] { "api/somiod/PetFeederSystem/DispenserStatus" });
                mClient.Disconnect(); 
            }
        }
        /// <summary>
        /// Creates the resource if it does not exist
        /// </summary>
        /// <param name="path"></param>
        /// <param name="resType"></param>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        private async Task CreateIfNotExists(string path, string resType, string resourceName)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = string.IsNullOrEmpty(path)
                        ? somiodApiUrl
                        : $"{somiodApiUrl}/{path}";

                    var request = new SomiodRequest
                    {
                        ResType = resType,
                        ResourceName = resourceName
                    };

                    string json = JsonConvert.SerializeObject(request);

                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode ||
                        response.StatusCode == HttpStatusCode.Conflict)
                        return;

                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"{response.StatusCode}: {error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao criar recurso {resourceName}: {ex.Message}");
            }
        }
        /// <summary>
        /// Initializes the required application, containers, and subscriptions for the PetFeederSystem in the
        /// underlying data store.
        /// </summary>
        /// <remarks>This method ensures that the necessary resources for the PetFeederSystem are created
        /// if they do not already exist. It is intended to be called during application startup or deployment to
        /// prepare the environment for operation.</remarks>
        /// <returns></returns>
        private async Task BootstrapSomiodAsync()
        {
            await CreateIfNotExists("", "application", "PetFeederSystem");
            await CreateIfNotExists("PetFeederSystem", "container", "DispenserStatus");
            await CreateIfNotExists("PetFeederSystem", "container", "BowlStatus");

            await CreateSubscriptionIfNotExists("PetFeederSystem/DispenserStatus", "SubDispenser");
            await CreateSubscriptionIfNotExists("PetFeederSystem/BowlStatus", "SubBowl");
        }

    }
}

