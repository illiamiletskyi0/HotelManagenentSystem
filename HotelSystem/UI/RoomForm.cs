using Services;
using Services.DTOs;
using Repositories;
using Data.Models;

namespace UI
{
    public partial class RoomForm : Form
    {
        private readonly RoomService _roomServices = new RoomService();
        private List<RoomDto> _rooms = new();

        public RoomForm()
        {
            InitializeComponent();
            LoadRooms();
        }

        private void LoadRooms()
        {
            try
            {
                _rooms = _roomServices.GetAll().ToList();
                dgvRooms.DataSource = new BindingSource { DataSource = _rooms };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load rooms: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadRooms();
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            using var edit = new RoomEditForm();
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _roomServices.Add(edit.Result);
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to add room: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvRooms.CurrentRow?.DataBoundItem is not RoomDto selected) return;

            using var edit = new RoomEditForm(selected);
            if (edit.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    var room = new RoomDto
                    {
                        Id = (int)edit.Result.Id,
                        RoomNumber = edit.Result.RoomNumber,
                        Floor = edit.Result.Floor,
                        Type = edit.Result.Type,
                        Description = edit.Result.Description,
                        MaxGuests = edit.Result.MaxGuests,
                        Characteristics = edit.Result.Characteristics,
                        Status = edit.Result.Status,
                        PricePerDay = edit.Result.PricePerDay
                    };

                    _roomServices.Update(room);
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to update room: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvRooms.CurrentRow?.DataBoundItem is not RoomDto selected) return;

            var result = MessageBox.Show($"Delete room {selected.RoomNumber}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                _roomServices.Delete((int)selected.Id);
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete room: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvRooms_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            BtnEdit_Click(sender, EventArgs.Empty);
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                dgvRooms.DataSource = new BindingSource { DataSource = _rooms };
                return;
            }

            var filtered = _rooms.Where(r =>
                r.RoomNumber.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (r.Type ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvRooms.DataSource = new BindingSource { DataSource = filtered };
        }
    }
}