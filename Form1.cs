using System.Diagnostics;
using JobSearch.Configuration;
using JobSearch.Constants;
using JobSearch.Services;

namespace JobSearch
{
    public partial class Form1 : Form
    {
        private readonly JobSearchService _jobSearchService;
        public Form1(AppSettings appSettings)
        {
            InitializeComponent();
            _jobSearchService = new JobSearchService(appSettings.ApiSettings);
        }
        void FillCountries()
        {
            cmbCountry.Items.AddRange(Countries.CodeMap.Keys.ToArray());
            cmbCountry.SelectedIndex = 0;
        }
        void DatetimePickerDefaultVallues()
        {
            dtPicPostedDate.Value = DateTime.Today.AddDays(-7);
            dtPicExpiryDate.Value = DateTime.Today;
        }

        void SetupListView()
        {
            listView1.Columns.Clear();

            foreach (var column in ListViewColumns.Columns)
                listView1.Columns.Add(column.Name, column.Width);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            FillCountries();
            DatetimePickerDefaultVallues();
            SetupListView();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string position = txtPosition.Text.Trim();
            if (string.IsNullOrEmpty(position))
            {
                MessageBox.Show("Type to position!", "Warning");
                return;
            }

            listView1.Items.Clear();
            btnSearch.Enabled = false;

            try
            {
                string location = cmbCountry.SelectedItem?.ToString() ?? "Turkey";
                var jobs = await _jobSearchService.SearchAsync(position, location);

                foreach (var listing in jobs)
                {
                    var item = new ListViewItem(listing.Title);
                    item.SubItems.Add(listing.Location);
                    item.SubItems.Add(listing.Publisher);
                    item.SubItems.Add(listing.Company);
                    item.SubItems.Add(listing.PostedDate);
                    item.SubItems.Add(listing.ExpiryDate);
                    item.SubItems.Add(listing.ApplyUrl);
                    item.Tag = listing.ApplyUrl;

                    if (listing.HasSponsor)
                    {
                        item.BackColor = Color.LightGreen;
                        item.ToolTipText = "Potential Sponsorship/Relocation Support!";
                    }

                    listView1.Items.Add(item);
                }

                if (jobs.Count == 0)
                    MessageBox.Show("No listings found. Try a different position or country.", "Information");
                else
                    MessageBox.Show($"{jobs.Count} listings found!", "Successfull");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
            finally
            {
                btnSearch.Enabled = true;
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select a listing!", "Warning");
                return;
            }

            string url = listView1.SelectedItems[0].Tag?.ToString() ?? "";

            if (!string.IsNullOrWhiteSpace(url) && url != "-")
            {
                try
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"The URL could not be redirected.: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("There is no application URL for this job posting.");
            }
        }
    }
}
