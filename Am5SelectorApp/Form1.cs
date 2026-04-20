using System;
using System.IO;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Am5SelectorApp
{
    public partial class Form1 : Form
    {
        
        List<Motherboard> vsechnyDesky = new List<Motherboard>();
       
        List<Motherboard> testovaciDesky = new List<Motherboard>();

        public Form1()
        {
            InitializeComponent();
            LoadFromFile();
        }

        public void ObnovitTabulku()
        {
            dgvBoards.DataSource = null;
            dgvBoards.DataSource = vsechnyDesky;
            lblTotalCount.Text = "Počet desek: " + vsechnyDesky.Count;
        }


        // Nacitani ze souboru
        private void LoadFromFile()
        {
            if (File.Exists("motherboards.txt"))
            {
                try
                {
                    string[] lines = File.ReadAllLines("motherboards.txt");
                    foreach (string line in lines)
                    {
                        string[] p = line.Split(';');
                        if (p.Length == 8) // Kontrolujeme ze v radku 8 parametru
                        {
                            vsechnyDesky.Add(new Motherboard
                            {
                                Znacka = p[0],
                                Model = p[1],
                                Chipset = p[2],
                                Format = p[3],
                                Sloty = int.Parse(p[4]),
                                Chladic = bool.Parse(p[5]),
                                WiFi = bool.Parse(p[6]),
                                Cena = double.Parse(p[7])
                            });
                        }
                    }
                    ObnovitTabulku();
                }
                catch 
                {
                    //Kdyz je soubor prazdny, proste nenahravame.
                }
            }
        }

        //button test startt
        private void btnTestMode_Click(object sender, EventArgs e)
        {
            
            testovaciDesky.Clear();

            // 10 zakladnich desk
            testovaciDesky.Add(new Motherboard { Znacka = "Asus", Model = "ROG Strix", Chipset = "X670E", Format = "ATX", Sloty = 4, Chladic = true, WiFi = true, Cena = 12000 });
            testovaciDesky.Add(new Motherboard { Znacka = "Gigabyte", Model = "Aorus Elite", Chipset = "B650", Format = "ATX", Sloty = 4, Chladic = true, WiFi = false, Cena = 5500 });
            testovaciDesky.Add(new Motherboard { Znacka = "MSI", Model = "PRO A620M", Chipset = "A620", Format = "mATX", Sloty = 2, Chladic = false, WiFi = false, Cena = 2500 });
            testovaciDesky.Add(new Motherboard { Znacka = "ASRock", Model = "Taichi", Chipset = "X870E", Format = "EATX", Sloty = 4, Chladic = true, WiFi = true, Cena = 15000 });
            testovaciDesky.Add(new Motherboard { Znacka = "Asus", Model = "Prime B650 Plus", Chipset = "B650", Format = "ATX", Sloty = 4, Chladic = true, WiFi = true, Cena = 4800 });
            testovaciDesky.Add(new Motherboard { Znacka = "MSI", Model = "MPG Carbon", Chipset = "B650E", Format = "ATX", Sloty = 4, Chladic = true, WiFi = true, Cena = 8900 });
            testovaciDesky.Add(new Motherboard { Znacka = "Gigabyte", Model = "DS3H", Chipset = "B650", Format = "mATX", Sloty = 4, Chladic = false, WiFi = false, Cena = 3800 });
            testovaciDesky.Add(new Motherboard { Znacka = "Asus", Model = "TUF Gaming", Chipset = "B650", Format = "ATX", Sloty = 4, Chladic = true, WiFi = true, Cena = 6200 });
            testovaciDesky.Add(new Motherboard { Znacka = "ASRock", Model = "Lightning", Chipset = "B850", Format = "ATX", Sloty = 4, Chladic = true, WiFi = false, Cena = 7100 });
            testovaciDesky.Add(new Motherboard { Znacka = "MSI", Model = "Nightshade", Chipset = "B840", Format = "MiniITX", Sloty = 2, Chladic = true, WiFi = true, Cena = 5900 });

            // add 10 zakladnich desk
            foreach (var deska in testovaciDesky)
            {
                vsechnyDesky.Add(deska);
            }

            ObnovitTabulku();
            MessageBox.Show("Testovací mód aktivován: Přidáno 10 desek.");
        }

        // button end test
        private void btnEndTest_Click(object sender, EventArgs e)
        {
            // Odstranujeme z hlavniho seznamu jen ty objekty, ktere jsou v testovacim seznamu
            foreach (var deska in testovaciDesky)
            {
                vsechnyDesky.Remove(deska);
            }

            
            testovaciDesky.Clear();

            ObnovitTabulku();
            MessageBox.Show("Testovací mód ukončen: Testovací desky byly odstraněny.");
        }





       
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            AddForm okno = new AddForm();
            if (okno.ShowDialog() == DialogResult.OK)
            {
                vsechnyDesky.Add(okno.NovaDeska);
                ObnovitTabulku();
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            
            if (double.TryParse(txtMaxPrice.Text, out double maxPrice))
            {
               
                var filteredList = vsechnyDesky.Where(deska => deska.Cena <= maxPrice).ToList();

                
                if (filteredList.Count == 0)
                {
                    MessageBox.Show("Zakladni desky mensi nez " + maxPrice + " neexistuje v seznamu!");
                }

                // Aktualizujeme tabulku s vysledkem filtrace.
                dgvBoards.DataSource = null;
                dgvBoards.DataSource = filteredList;
            }
            else
            {
                
                MessageBox.Show("Jenom cislovky!");
            }
        }

        
        private void dgvBoards_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void txtMaxPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtMaxPrice.Text = "";
            ObnovitTabulku();
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            if (cbSort.SelectedItem == null)
            {
                MessageBox.Show("Prosím, vyberte filtr nebo řazení!");
                return;
            }

            string selected = cbSort.SelectedItem.ToString();

            // Vytvarime docasnou kopii uplneho seznamu pro zobrazeni abychom nezkazili hlavni seznam vsechnyDesky.

            List<Motherboard> vysledek = vsechnyDesky.ToList();

            switch (selected)
            {
                case "Cena (od nejlevnější)":
                    vysledek = vysledek.OrderBy(d => d.Cena).ToList();
                    break;

                case "Cena (od nejdražší)":
                    vysledek = vysledek.OrderByDescending(d => d.Cena).ToList();
                    break;

                case "Podle chipsetu":
                    vysledek = vysledek.OrderBy(d => d.Chipset).ToList();
                    break;

                // filtr chladic 
                case "Pouze s chladičem":
                    vysledek = vysledek.Where(d => d.Chladic == true).ToList();
                    break;

                case "Pouze bez chladiče":
                    vysledek = vysledek.Where(d => d.Chladic == false).ToList();
                    break;

                // filtr WI-FI 
                case "Pouze s Wi-Fi":
                    vysledek = vysledek.Where(d => d.WiFi == true).ToList();
                    break;

                case "Pouze bez Wi-Fi":
                    vysledek = vysledek.Where(d => d.WiFi == false).ToList();
                    break;

                case "Všechny":
                    
                    break;
            }

            
            dgvBoards.DataSource = null;
            dgvBoards.DataSource = vysledek;


        }

        private void btnSaveToFile_Click(object sender, EventArgs e)
        {
            
            string message = "Jste si jisti, že chcete uložit data do souboru? \n\n" +
                             "Upozornění: Pokud jste neukončili Test mode, budou testovací základní desky " +
                             "uloženy do vaší databáze и načteny při příštím spuštění. \n\n" +
                             "Chcete pokračovat?";

            // dialog box yes no
            DialogResult result = MessageBox.Show(message,
                                                  "Potvrzení uložení",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            // check user answer
            if (result == DialogResult.Yes)
            {
                // if yes ===> save
                try
                {
                    using (StreamWriter sw = new StreamWriter("motherboards.txt"))
                    {
                        foreach (var board in vsechnyDesky)
                        {
                            sw.WriteLine($"{board.Znacka};{board.Model};{board.Chipset};{board.Format};{board.Sloty};{board.Chladic};{board.WiFi};{board.Cena}");
                        }
                    }
                    MessageBox.Show("Data byla úspěšně uložena!", "Hotovo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Chyba při ukládání: " + ex.Message, "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // if no----> nic nedaleme
                
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // check prazdny nebo ne
            if (vsechnyDesky.Count == 0)
            {
                MessageBox.Show("Seznam je prázdný, není co mazat.", "Informace", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // ask user 
            string message = "Co si přejete udělat?\n\n" +
                             "Ano - Smazat pouze vybraný řádek\n" +
                             "Ne - Smazat úplně všechno\n" +
                             "Storno - Zrušit akci";

            DialogResult result = MessageBox.Show(message,
                                                  "Smazat data",
                                                  MessageBoxButtons.YesNoCancel,
                                                  MessageBoxIcon.Warning);

            
            if (result == DialogResult.Yes)
            {
                // smazat 1 radek
                if (dgvBoards.SelectedRows.Count > 0)
                {
                    // get zakladni desky z radku
                    var selectedBoard = (Motherboard)dgvBoards.SelectedRows[0].DataBoundItem;

                    vsechnyDesky.Remove(selectedBoard);
                    ObnovitTabulku();
                }
                else
                {
                    MessageBox.Show("Prosím, vyberte v tabulce celý řádek (kliknutím vlevo), který chcete smazat.",
                                    "Upozornění", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            else if (result == DialogResult.No)
            {
                // smazat seznam
                
                DialogResult confirmAll = MessageBox.Show("Opravdu chcete smazat VŠECHNA data? Tuto akci nelze vrátit.",
                                                          "Potvrzení smazání všeho",
                                                          MessageBoxButtons.OKCancel,
                                                          MessageBoxIcon.Stop);

                if (confirmAll == DialogResult.OK)
                {
                    vsechnyDesky.Clear();
                    ObnovitTabulku();
                }
            }
            
        }

    }
}