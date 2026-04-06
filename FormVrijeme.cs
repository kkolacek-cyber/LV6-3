namespace VrijemeApp {
    public partial class FormVrijeme : Form {
        private Vrijeme? vrijeme;
        private System.Windows.Forms.Timer timer;
 
        public FormVrijeme() {
            InitializeComponent();
            OsvjeziPodatke();
            PostaviTimer();
        }
 
        private void OsvjeziPodatke() {
            try {
                vrijeme = new Vrijeme();
                PopuniGradove();
                PopuniNajtoplije();
                PopuniNajhladnije();
            }
            catch (Exception ex) {
                MessageBox.Show(
                    $"Greška pri dohvaćanju podataka:\n{ex.Message}",
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
 
        private void PostaviTimer() {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 5 * 60 * 1000; // 5 minuta
            timer.Tick += (s, e) => OsvjeziPodatke();
            timer.Start();
        }
 
        private void PopuniGradove() {
            string? odabraniGrad = cbGrad.SelectedItem?.ToString();
 
            cbGrad.Items.Clear();
            foreach (string grad in vrijeme.DohvatiGradove()) {
                cbGrad.Items.Add(grad);
            }
 
            if (odabraniGrad != null && cbGrad.Items.Contains(odabraniGrad))
                cbGrad.SelectedItem = odabraniGrad;
            else if (cbGrad.Items.Count > 0)
                cbGrad.SelectedIndex = 0;
        }
 
        private void PopuniNajtoplije() {
            lbNajtopliji.Items.Clear();
            foreach (var grad in vrijeme.DohvatiNajtoplijeGradove(5)) {
                lbNajtopliji.Items.Add(grad.ToString());
            }
        }
 
        private void PopuniNajhladnije() {
            lbNajhladniji.Items.Clear();
            foreach (var grad in vrijeme.DohvatiNajhladnijeGradove(5)) {
                lbNajhladniji.Items.Add(grad.ToString());
            }
        }
 
        private void PrikaziPodatkeZaGrad(string grad) {
            try {
                VrijemePodatak? podatak = vrijeme?.DohvatiPodatkeZaGrad(grad);
                if (podatak == null) return;
 
                lblGrad.Text = podatak.Grad;
                lblTemperatura.Text = podatak.TemperaturaZaPrikaz;
                lblVlaga.Text = podatak.VlagaZaPrikaz;
                lblTlak.Text = podatak.TlakZaPrikaz;
            }
            catch (Exception ex) {
                MessageBox.Show(
                    $"Greška pri prikazu podataka:\n{ex.Message}",
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
 
        private void cbGrad_SelectedIndexChanged(object sender, EventArgs e) {
            if (cbGrad.SelectedItem != null)
                PrikaziPodatkeZaGrad(cbGrad.SelectedItem.ToString());
        }
    }
}