using SomiodWebApplication.Helpers;
using SomiodWebApplication.Requests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace UtilizadorDispensador
{
    public partial class AppEndUser : Form
    {
        private readonly string somiodApiUrl = "http://localhost:62999/api/somiod";
        public AppEndUser()
        {
            InitializeComponent();
        }

        private void buttonDispensarComida_Click(object sender, EventArgs e)
        {
            int quantityToDispense = (int)numericUpDownDispensarComida.Value;
            publishDispenseRequestAsync(quantityToDispense);

        }

        private async Task publishDispenseRequestAsync(int quantityToDispense)
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"{somiodApiUrl}/PetFeederSystem/DispenserStatus";
                

                // XML QUE VAI NO CONTENT
                string xmlQuantity =
                    $"<quantity>{quantityToDispense}</quantity>";

                var request = new ContentInstanceRequest
                {
                    ResType = "content-instance",
                    ResourceName = NameGenerator.GenerateResourceName("cont_i"),
                    ContentType = "application/xml",
                    Content = xmlQuantity
                };

                string json = JsonConvert.SerializeObject(request);

                var httpContent = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync(url, httpContent);
                response.EnsureSuccessStatusCode();
            }
        }
    }
}
