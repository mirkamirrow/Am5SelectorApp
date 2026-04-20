using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Am5SelectorApp
{
    public partial class AddForm : Form
    {
        public Motherboard NovaDeska { get; set; }

        public AddForm()
        {
            InitializeComponent();
        }

        
        private void btnSave_Click(object sender, EventArgs e)
        {
            
            try
            {
                //KONTROLA: jestli uzivatel vybral prvky v rozbalovacich seznamech.
                if (cmbChipset.SelectedItem == null || cmbFormat.SelectedItem == null || cmbSlots.SelectedItem == null)
                {
                    MessageBox.Show("Prosím, vyberte chipset, formát a počet slotů!");
                    return;
                }

                // KONTROLA: jestli uzivatel zadal nazev znacky, modelu a cenu.

                if (string.IsNullOrWhiteSpace(txtZnacka.Text) ||
                    string.IsNullOrWhiteSpace(txtModel.Text) ||
                    string.IsNullOrWhiteSpace(txtCena.Text))
                {
                    MessageBox.Show("Prosím, vyplňte značku, model a cenu!");
                    return;
                }

                // Jestli vsechny kontroly prosly, vytvarime objekt.
                NovaDeska = new Motherboard
                {
                    Znacka = txtZnacka.Text,
                    Model = txtModel.Text,
                    Chipset = cmbChipset.SelectedItem.ToString(),
                    Format = cmbFormat.SelectedItem.ToString(),
                    Sloty = int.Parse(cmbSlots.SelectedItem.ToString()),
                    Chladic = chkChladic.Checked,
                    WiFi = chkWiFi.Checked,
                    Cena = double.Parse(txtCena.Text)
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                
                MessageBox.Show("Chyba: Zadejte platnou cenu (pouze čísla)!");
            }
        }
        

        private void cmbChipset_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
