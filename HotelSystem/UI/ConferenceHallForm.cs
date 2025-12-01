using Services;
using Services.DTOs;

namespace UI
{
    public partial class ConferenceHallForm : Form
    {
        private readonly ConferenceHallService _conferenceHallService = new ConferenceHallService();
        private List<ConferenceHallDto> _conferenceHalls = new();

        public ConferenceHallForm()
        {
            InitializeComponent();
            LoadConferenceHalls();
        }

        private void LoadConferenceHalls()
        {
            try
            {
                _conferenceHalls = _conferenceHallService.GetAll().ToList();
                dgvConferenceHalls.DataSource = new BindingSource { DataSource = _conferenceHalls };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load conference halls: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadConferenceHalls();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new ConferenceHallEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _conferenceHallService.Add(edit.Result);
                    LoadConferenceHalls();
                    MessageBox.Show("Conference hall added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add conference hall: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvConferenceHalls.CurrentRow?.DataBoundItem is not ConferenceHallDto selected)
            {
                MessageBox.Show("Please select a conference hall to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var edit = new ConferenceHallEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _conferenceHallService.Update(edit.Result);
                    LoadConferenceHalls();
                    MessageBox.Show("Conference hall updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update conference hall: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvConferenceHalls.CurrentRow?.DataBoundItem is not ConferenceHallDto selected)
            {
                MessageBox.Show("Please select a conference hall to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Delete conference hall '{selected.HallName}'? This action cannot be undone.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _conferenceHallService.Delete(selected.Id);
                LoadConferenceHalls();
                MessageBox.Show("Conference hall deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete conference hall: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvConferenceHalls_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvConferenceHalls.DataSource = new BindingSource { DataSource = _conferenceHalls };
                return;
            }

            var filtered = _conferenceHalls.Where(ch =>
                ch.HallName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (ch.Status ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvConferenceHalls.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}