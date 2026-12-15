
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Forms
{
    public class FrmBooking : Form
    {
        private DataGridView dgvMachines;
        private DataGridView dgvBookings;
        private DataGridView dgvSessions;

        private Button btnReserve;
        private Button btnConfirmArrival;
        private Button btnCancel;
        private Button btnStartWash;
        private Button btnPrepareWait;
        private Button btnContinueWash;
        private Button btnCompleteWash;
        private Button btnReturnEarly;

        private ComboBox cboWashMode;

        private Label lblCountdown;
        private Label lblStatus;
        private Label lblDuration;

        private System.Windows.Forms.Timer bookingTimer;
        private bool isLoadingModes = false;
        private bool isRefreshing = false;
        private int timerTickCount = 0;

        public FrmBooking()
        {
            InitializeUI();

            LoadMachines();
            LoadBookings();
            LoadSessions();

            bookingTimer = new System.Windows.Forms.Timer();
            bookingTimer.Interval = 1000;
            bookingTimer.Tick += BookingTimer_Tick;
            bookingTimer.Start();

            FormClosing += FrmBooking_FormClosing;
        }

        private void InitializeUI()
        {
            Text = "Quản lý đặt máy giặt";
            Size = new Size(1100, 1000);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);
            AutoScroll = true;

            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ ĐẶT MÁY GIẶT",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 80, 140),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblMachineTitle = new Label
            {
                Text = "DANH SÁCH MÁY GIẶT ĐANG TRỐNG",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(25, 70),
                AutoSize = true
            };

            dgvMachines = CreateGrid(
                new Point(25, 100),
                new Size(1020, 140));

            btnReserve = CreateButton(
                "ĐẶT NGAY",
                new Point(25, 250),
                new Size(150, 40),
                Color.FromArgb(40, 130, 90));

            btnReserve.Click += BtnReserve_Click;

            Label lblBookingTitle = new Label
            {
                Text = "CÁC LƯỢT ĐẶT MÁY CỦA BẠN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(25, 310),
                AutoSize = true
            };

            dgvBookings = CreateGrid(
                new Point(25, 340),
                new Size(1020, 145));

            dgvBookings.SelectionChanged += DgvBookings_SelectionChanged;

            lblCountdown = new Label
            {
                Text = "Thời gian giữ máy: --:--",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkRed,
                Location = new Point(25, 495),
                AutoSize = true
            };

            btnConfirmArrival = CreateButton(
                "XÁC NHẬN ĐÃ ĐẾN MÁY",
                new Point(25, 530),
                new Size(230, 40),
                Color.FromArgb(35, 110, 180));

            btnConfirmArrival.Enabled = false;
            btnConfirmArrival.Click += BtnConfirmArrival_Click;

            btnCancel = CreateButton(
                "HỦY LƯỢT ĐẶT",
                new Point(270, 530),
                new Size(170, 40),
                Color.FromArgb(190, 70, 70));

            btnCancel.Enabled = false;
            btnCancel.Click += BtnCancel_Click;

            Label lblModeTitle = new Label
            {
                Text = "CHỌN CHẾ ĐỘ GIẶT",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(25, 595),
                AutoSize = true
            };

            Label lblModeDescription = new Label
            {
                Text = "Chọn chế độ máy hỗ trợ. Thời lượng được lấy tự động theo chế độ.",
                Location = new Point(25, 625),
                AutoSize = true,
                ForeColor = Color.FromArgb(80, 80, 80)
            };

            cboWashMode = new ComboBox
            {
                Location = new Point(25, 655),
                Size = new Size(260, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cboWashMode.SelectedIndexChanged += CboWashMode_SelectedIndexChanged;

            lblDuration = new Label
            {
                Text = "Thời lượng: Chưa chọn chế độ",
                Location = new Point(310, 660),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 80, 140)
            };

            btnStartWash = CreateButton(
                "BẮT ĐẦU GIẶT",
                new Point(25, 705),
                new Size(180, 40),
                Color.FromArgb(40, 130, 90));

            btnStartWash.Enabled = false;
            btnStartWash.Click += BtnStartWash_Click;

            btnPrepareWait = CreateButton(
                "XÁC NHẬN CHỜ CHU TRÌNH TRƯỚC",
                new Point(220, 705),
                new Size(300, 40),
                Color.FromArgb(210, 140, 40));

            btnPrepareWait.Enabled = false;
            btnPrepareWait.Click += BtnPrepareWait_Click;

            Label lblSessionTitle = new Label
            {
                Text = "CÁC PHIÊN GIẶT CỦA BẠN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(25, 770),
                AutoSize = true
            };

            dgvSessions = CreateGrid(
                new Point(25, 800),
                new Size(1020, 150));

            dgvSessions.SelectionChanged += DgvSessions_SelectionChanged;

            btnContinueWash = CreateButton(
                "BẮT ĐẦU SAU KHI CHU TRÌNH TRƯỚC KẾT THÚC",
                new Point(25, 965),
                new Size(390, 40),
                Color.FromArgb(35, 110, 180));

            btnContinueWash.Enabled = false;
            btnContinueWash.Click += BtnContinueWash_Click;

            btnCompleteWash = CreateButton(
                "XÁC NHẬN GIẶT XONG",
                new Point(430, 965),
                new Size(210, 40),
                Color.FromArgb(40, 130, 90));

            btnCompleteWash.Enabled = false;
            btnCompleteWash.Click += BtnCompleteWash_Click;

            btnReturnEarly = CreateButton(
                "TRẢ MÁY SỚM",
                new Point(655, 965),
                new Size(160, 40),
                Color.FromArgb(190, 100, 50));

            btnReturnEarly.Enabled = false;
            btnReturnEarly.Click += BtnReturnEarly_Click;

            lblStatus = new Label
            {
                Text = "Vui lòng chọn máy giặt để đặt.",
                Location = new Point(25, 1020),
                Size = new Size(1000, 45),
                ForeColor = Color.FromArgb(70, 70, 70)
            };

            Controls.AddRange(new Control[]
            {
                lblTitle,
                lblMachineTitle,
                dgvMachines,
                btnReserve,
                lblBookingTitle,
                dgvBookings,
                lblCountdown,
                btnConfirmArrival,
                btnCancel,
                lblModeTitle,
                lblModeDescription,
                cboWashMode,
                lblDuration,
                btnStartWash,
                btnPrepareWait,
                lblSessionTitle,
                dgvSessions,
                btnContinueWash,
                btnCompleteWash,
                btnReturnEarly,
                lblStatus
            });
        }

        private DataGridView CreateGrid(Point location, Size size)
        {
            DataGridView grid = new DataGridView
            {
                Location = location,
                Size = size,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AutoGenerateColumns = true
            };

            grid.CellFormatting += Grid_CellFormatting;

            return grid;
        }

        private Button CreateButton(
            string text,
            Point location,
            Size size,
            Color backColor)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private int GetTenantID()
        {
            if (Session.TenantID == null ||
                Session.TenantID.Value <= 0)
            {
                throw new Exception(
                    "Không tìm thấy thông tin người thuê. Vui lòng đăng nhập lại.");
            }

            return Session.TenantID.Value;
        }

        private void LoadMachines()
        {
            try
            {
                string sql = @"
                    SELECT
                        m.MachineID,
                        m.MachineName,
                        m.Status,
                        m.Description
                    FROM WashingMachines m
                    WHERE m.Status = 'Available'
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM LaundryBookings b
                            WHERE b.MachineID = m.MachineID
                                AND b.BookingStatus IN
                                    ('Pending', 'Confirmed', 'InProgress')
                        )
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM LaundryQueue q
                            WHERE q.MachineID = m.MachineID
                                AND q.QueueStatus = 'Offered'
                                AND q.OfferExpiresAt > SYSDATETIME()
                        )
                    ORDER BY m.MachineID";

                dgvMachines.DataSource = Database.GetData(sql);

                SetHeader(dgvMachines, "MachineID", "Mã máy");
                SetHeader(dgvMachines, "MachineName", "Tên máy");
                SetHeader(dgvMachines, "Status", "Trạng thái");
                SetHeader(dgvMachines, "Description", "Mô tả");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách máy giặt.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadBookings()
        {
            try
            {
                int tenantID = GetTenantID();

                dgvBookings.DataSource =
                    LaundryBookingDAL.GetByTenant(tenantID);

                SetHeader(dgvBookings, "BookingID", "Mã lượt");
                SetHeader(dgvBookings, "MachineID", "Mã máy");
                SetHeader(dgvBookings, "MachineName", "Máy giặt");
                SetHeader(dgvBookings, "BookingStatus", "Trạng thái");
                SetHeader(dgvBookings, "StartTime", "Thời điểm bắt đầu");
                SetHeader(dgvBookings, "EndTime", "Thời điểm dự kiến kết thúc");
                SetHeader(dgvBookings, "ReservationExpiresAt", "Hạn xác nhận");
                SetHeader(dgvBookings, "ArrivalCondition", "Tình trạng máy");

                UpdateBookingButtons();
                UpdateCountdown();
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    "Không thể tải danh sách lượt đặt: " + ex.Message;
            }
        }

        private void LoadSessions()
        {
            try
            {
                int tenantID = GetTenantID();

                dgvSessions.DataSource =
                    LaundryMachineSessionDAL.GetByTenant(tenantID);

                SetHeader(dgvSessions, "SessionID", "Mã phiên");
                SetHeader(dgvSessions, "BookingID", "Mã lượt đặt");
                SetHeader(dgvSessions, "MachineID", "Mã máy");
                SetHeader(dgvSessions, "MachineName", "Máy giặt");
                SetHeader(dgvSessions, "ArrivalTime", "Thời điểm đến máy");
                SetHeader(dgvSessions, "WashStartTime", "Thời điểm bắt đầu giặt");
                SetHeader(dgvSessions, "ExpectedEndTime", "Thời điểm dự kiến xong");
                SetHeader(dgvSessions, "ActualEndTime", "Thời điểm kết thúc thực tế");
                SetHeader(dgvSessions, "WashDuration", "Thời lượng (phút)");
                SetHeader(dgvSessions, "WashMode", "Chế độ giặt");
                SetHeader(dgvSessions, "DoorStatus", "Cửa máy");
                SetHeader(dgvSessions, "PowerStatus", "Nguồn điện");
                SetHeader(dgvSessions, "SessionStatus", "Trạng thái phiên");
                SetHeader(dgvSessions, "Note", "Ghi chú");

                UpdateSessionButtons();
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    "Không thể tải danh sách phiên giặt: " + ex.Message;
            }
        }

        private void SetHeader(
            DataGridView grid,
            string columnName,
            string headerText)
        {
            if (grid.Columns.Contains(columnName))
                grid.Columns[columnName].HeaderText = headerText;
        }

        private void Grid_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            DataGridView grid = sender as DataGridView;

            if (grid == null || e.Value == null)
                return;

            string columnName = grid.Columns[e.ColumnIndex].Name;
            string value = e.Value.ToString() ?? "";

            switch (columnName)
            {
                case "Status":
                    if (value == "Available")
                        e.Value = "Đang trống";
                    else if (value == "InUse")
                        e.Value = "Đang sử dụng";
                    else if (value == "Maintenance")
                        e.Value = "Đang bảo trì";
                    break;

                case "BookingStatus":
                    if (value == "Pending")
                        e.Value = "Chờ xác nhận";
                    else if (value == "Confirmed")
                        e.Value = "Đã xác nhận";
                    else if (value == "InProgress")
                        e.Value = "Đang giặt";
                    else if (value == "Completed")
                        e.Value = "Đã hoàn tất";
                    else if (value == "Cancelled")
                        e.Value = "Đã hủy";
                    break;

                case "ArrivalCondition":
                    if (value == "READY")
                        e.Value = "Máy đã sẵn sàng";
                    else if (value == "PREVIOUS_WASH_RUNNING")
                        e.Value = "Chu trình trước đang chạy";
                    break;

                case "SessionStatus":
                    if (value == "WaitingForPreviousWash")
                        e.Value = "Đang chờ chu trình trước";
                    else if (value == "InProgress")
                        e.Value = "Đang giặt";
                    else if (value == "Completed")
                        e.Value = "Đã hoàn tất";
                    break;

                case "DoorStatus":
                    if (value == "Open")
                        e.Value = "Đang mở";
                    else if (value == "Closed")
                        e.Value = "Đang đóng";
                    break;

                case "PowerStatus":
                    if (value == "On")
                        e.Value = "Đang bật";
                    else if (value == "Off")
                        e.Value = "Đã tắt";
                    break;
            }

            e.FormattingApplied = true;
        }

        private void BtnReserve_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvMachines.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn một máy giặt.");
                    return;
                }

                int machineID = Convert.ToInt32(
                    dgvMachines.CurrentRow.Cells["MachineID"].Value);

                int tenantID = GetTenantID();

                DialogResult confirm = MessageBox.Show(
                    "Bạn muốn đặt máy giặt này ngay bây giờ?\n\n" +
                    "Sau khi đặt thành công, máy sẽ được giữ trong 15 phút để bạn đến xác nhận.",
                    "Xác nhận đặt máy",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string result =
                    LaundryBookingDAL.ReserveMachine(machineID, tenantID);

                MessageBox.Show(result, "Thông báo");

                RefreshAll();
                lblStatus.Text = "Đã cập nhật danh sách đặt máy.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không thể đặt máy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void BtnConfirmArrival_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBookings.CurrentRow == null)
                    return;

                string status = GetCellText(
                    dgvBookings.CurrentRow, "BookingStatus");

                if (status != "Pending")
                {
                    MessageBox.Show(
                        "Lượt đặt này không còn ở trạng thái chờ xác nhận.");
                    return;
                }

                int bookingID = Convert.ToInt32(
                    dgvBookings.CurrentRow.Cells["BookingID"].Value);

                int tenantID = GetTenantID();

                DialogResult choice = MessageBox.Show(
                    "Hãy xác nhận tình trạng máy giặt:\n\n" +
                    "YES: Lồng giặt đã trống hoặc cửa máy đã mở được.\n\n" +
                    "NO: Máy vẫn còn đồ và cửa chưa mở được, chu trình trước vẫn đang chạy.\n\n" +
                    "CANCEL: Chưa xác nhận.",
                    "Xác nhận tình trạng máy",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (choice == DialogResult.Cancel)
                    return;

                string arrivalCondition =
                    choice == DialogResult.Yes
                    ? "READY"
                    : "PREVIOUS_WASH_RUNNING";

                string result = LaundryBookingDAL.ConfirmArrival(
                    bookingID,
                    tenantID,
                    arrivalCondition);

                MessageBox.Show(result, "Thông báo");

                if (arrivalCondition == "PREVIOUS_WASH_RUNNING")
                {
                    MessageBox.Show(
                        "Hệ thống đã ghi nhận chu trình trước vẫn đang chạy.\n\n" +
                        "Bạn chưa thể bắt đầu giặt ngay. Hãy chọn lượt đặt đã xác nhận, sau đó xác nhận chờ chu trình trước.",
                        "Chờ máy hoàn tất",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Máy đã được xác nhận sẵn sàng.\n\n" +
                        "Hãy chọn chế độ giặt ở khu vực bên dưới. Thời lượng sẽ được lấy tự động theo chế độ.",
                        "Máy đã sẵn sàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không thể xác nhận",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LoadWashModes(int machineID)
        {
            isLoadingModes = true;

            try
            {
                cboWashMode.Items.Clear();
                cboWashMode.SelectedIndex = -1;
                lblDuration.Text = "Thời lượng: Chưa chọn chế độ";

                if (machineID <= 0)
                    return;

                var modes = LaundryWashModeDAL.GetModes(machineID);

                foreach (WashModeOption mode in modes)
                    cboWashMode.Items.Add(mode);

                if (cboWashMode.Items.Count == 0)
                    lblDuration.Text = "Máy chưa có dữ liệu chế độ giặt.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải chế độ giặt: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingModes = false;
            }

            UpdateActionButtons();
        }

        private void ClearWashModes()
        {
            isLoadingModes = true;

            cboWashMode.Items.Clear();
            cboWashMode.SelectedIndex = -1;
            lblDuration.Text = "Thời lượng: Chưa chọn chế độ";

            isLoadingModes = false;

            UpdateActionButtons();
        }

        private void CboWashMode_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (isLoadingModes)
                return;

            WashModeOption mode =
                cboWashMode.SelectedItem as WashModeOption;

            if (mode == null)
            {
                lblDuration.Text = "Thời lượng: Chưa chọn chế độ";
            }
            else
            {
                lblDuration.Text =
                    "Thời lượng dự kiến: " +
                    mode.DurationMinutes +
                    " phút";
            }

            UpdateActionButtons();
        }

        private void BtnStartWash_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBookings.CurrentRow == null)
                    return;

                int bookingID = Convert.ToInt32(
                    dgvBookings.CurrentRow.Cells["BookingID"].Value);

                int tenantID = GetTenantID();

                WashModeOption mode =
                    cboWashMode.SelectedItem as WashModeOption;

                if (mode == null)
                {
                    MessageBox.Show("Vui lòng chọn chế độ giặt.");
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Bạn muốn bắt đầu giặt theo chế độ " +
                    mode.DisplayName + "?\n\n" +
                    "Thời lượng dự kiến: " +
                    mode.DurationMinutes + " phút.",
                    "Xác nhận bắt đầu giặt",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string result = LaundryMachineSessionDAL.StartWash(
                    bookingID,
                    tenantID,
                    mode.ModeCode);

                MessageBox.Show(result, "Thông báo");

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể bắt đầu giặt: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnPrepareWait_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBookings.CurrentRow == null)
                    return;

                int bookingID = Convert.ToInt32(
                    dgvBookings.CurrentRow.Cells["BookingID"].Value);

                int tenantID = GetTenantID();

                DialogResult confirm = MessageBox.Show(
                    "Máy vẫn đang chạy chu trình trước.\n\n" +
                    "Bạn muốn xác nhận chờ chu trình trước hoàn tất không?",
                    "Xác nhận chờ",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string result = LaundryMachineSessionDAL.StartWash(
                    bookingID,
                    tenantID);

                MessageBox.Show(result, "Thông báo");

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tạo phiên chờ: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnContinueWash_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSessions.CurrentRow == null)
                    return;

                WashModeOption mode =
                    cboWashMode.SelectedItem as WashModeOption;

                if (mode == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn chế độ giặt trước khi tiếp tục.");
                    return;
                }

                int sessionID = Convert.ToInt32(
                    dgvSessions.CurrentRow.Cells["SessionID"].Value);

                int tenantID = GetTenantID();

                DialogResult confirm = MessageBox.Show(
                    "Bạn xác nhận chu trình trước đã hoàn tất và máy đã an toàn để sử dụng?\n\n" +
                    "Chế độ mới: " + mode.DisplayName + "\n" +
                    "Thời lượng: " + mode.DurationMinutes + " phút.",
                    "Xác nhận bắt đầu chu trình mới",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string result =
                    LaundryMachineSessionDAL.ContinueAfterPreviousWash(
                        sessionID,
                        tenantID,
                        mode.ModeCode);

                MessageBox.Show(result, "Thông báo");

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tiếp tục giặt: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnCompleteWash_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSessions.CurrentRow == null)
                    return;

                if (!CanCompleteSelectedSession())
                {
                    MessageBox.Show(
                        "Chưa đến thời điểm dự kiến kết thúc chu trình giặt.",
                        "Chưa thể hoàn tất",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                int sessionID = Convert.ToInt32(
                    dgvSessions.CurrentRow.Cells["SessionID"].Value);

                int tenantID = GetTenantID();

                DialogResult confirm = MessageBox.Show(
                    "Bạn xác nhận chu trình giặt đã hoàn tất?",
                    "Xác nhận giặt xong",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                string result =
                    LaundryMachineSessionDAL.CompleteWash(
                        sessionID,
                        tenantID);

                MessageBox.Show(result, "Thông báo");

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể hoàn tất phiên giặt: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnReturnEarly_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvSessions.CurrentRow == null)
                    return;

                int sessionID = Convert.ToInt32(
                    dgvSessions.CurrentRow.Cells["SessionID"].Value);

                int tenantID = GetTenantID();

                DialogResult confirm = MessageBox.Show(
                    "Bạn có chắc chắn muốn xác nhận trả máy sớm?\n\n" +
                    "Thao tác này sẽ kết thúc phiên giặt trong hệ thống.\n\n" +
                    "Chỉ xác nhận khi chu trình đã thực sự kết thúc và máy an toàn để mở cửa. Khi kết nối máy thật, hệ thống cần kiểm tra cảm biến an toàn trước khi mở khóa.",
                    "Xác nhận trả máy sớm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                string result =
                    LaundryMachineSessionDAL.ReturnMachineEarly(
                        sessionID,
                        tenantID);

                MessageBox.Show(result, "Thông báo");

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể trả máy sớm: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBookings.CurrentRow == null)
                    return;

                int bookingID = Convert.ToInt32(
                    dgvBookings.CurrentRow.Cells["BookingID"].Value);

                int tenantID = GetTenantID();

                DialogResult confirm = MessageBox.Show(
                    "Bạn có chắc chắn muốn hủy lượt đặt này?",
                    "Xác nhận hủy",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                int result = LaundryBookingDAL.Cancel(
                    bookingID,
                    tenantID);

                if (result > 0)
                {
                    MessageBox.Show(
                        "Đã hủy lượt đặt thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Không thể hủy lượt đặt này. Lượt đặt có thể đã được xác nhận hoặc đã kết thúc.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Không thể hủy lượt đặt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void DgvBookings_SelectionChanged(
            object sender,
            EventArgs e)
        {
            UpdateBookingButtons();
            UpdateCountdown();

            if (dgvBookings.CurrentRow == null)
            {
                ClearWashModes();
                return;
            }

            string status = GetCellText(
                dgvBookings.CurrentRow, "BookingStatus");

            string condition = GetCellText(
                dgvBookings.CurrentRow, "ArrivalCondition");

            if (status == "Confirmed" &&
                (condition == "READY" ||
                 condition == "PREVIOUS_WASH_RUNNING"))
            {
                int machineID = Convert.ToInt32(
                    dgvBookings.CurrentRow.Cells["MachineID"].Value);

                LoadWashModes(machineID);
            }
            else
            {
                ClearWashModes();
            }

            UpdateActionButtons();
        }

        private void DgvSessions_SelectionChanged(
            object sender,
            EventArgs e)
        {
            UpdateSessionButtons();

            if (dgvSessions.CurrentRow == null)
            {
                UpdateActionButtons();
                return;
            }

            string status = GetCellText(
                dgvSessions.CurrentRow, "SessionStatus");

            if (status == "WaitingForPreviousWash")
            {
                int machineID = Convert.ToInt32(
                    dgvSessions.CurrentRow.Cells["MachineID"].Value);

                LoadWashModes(machineID);
            }
            else
            {
                ClearWashModes();
            }

            UpdateActionButtons();
        }

        private void UpdateBookingButtons()
        {
            btnConfirmArrival.Enabled = false;
            btnCancel.Enabled = false;

            if (dgvBookings.CurrentRow == null)
                return;

            string status = GetCellText(
                dgvBookings.CurrentRow, "BookingStatus");

            btnConfirmArrival.Enabled = status == "Pending";
            btnCancel.Enabled = status == "Pending";
        }

        private void UpdateActionButtons()
        {
            btnStartWash.Enabled = false;
            btnPrepareWait.Enabled = false;
            btnContinueWash.Enabled = false;

            bool hasMode =
                cboWashMode.SelectedItem is WashModeOption;

            if (dgvBookings.CurrentRow != null)
            {
                string status = GetCellText(
                    dgvBookings.CurrentRow, "BookingStatus");

                string condition = GetCellText(
                    dgvBookings.CurrentRow, "ArrivalCondition");

                if (status == "Confirmed" &&
                    condition == "READY")
                {
                    btnStartWash.Enabled = hasMode;
                }

                if (status == "Confirmed" &&
                    condition == "PREVIOUS_WASH_RUNNING")
                {
                    btnPrepareWait.Enabled = true;
                }
            }

            if (dgvSessions.CurrentRow != null)
            {
                string sessionStatus = GetCellText(
                    dgvSessions.CurrentRow, "SessionStatus");

                btnContinueWash.Enabled =
                    sessionStatus == "WaitingForPreviousWash" &&
                    hasMode;
            }

            UpdateSessionButtons();
        }

        private void UpdateSessionButtons()
        {
            btnCompleteWash.Enabled = false;
            btnReturnEarly.Enabled = false;

            if (dgvSessions.CurrentRow == null)
                return;

            string status = GetCellText(
                dgvSessions.CurrentRow, "SessionStatus");

            if (status != "InProgress")
                return;

            btnReturnEarly.Enabled = true;
            btnCompleteWash.Enabled = CanCompleteSelectedSession();
        }

        private bool CanCompleteSelectedSession()
        {
            if (dgvSessions.CurrentRow == null)
                return false;

            if (!dgvSessions.Columns.Contains("SessionStatus") ||
                !dgvSessions.Columns.Contains("ExpectedEndTime"))
                return false;

            string status = GetCellText(
                dgvSessions.CurrentRow, "SessionStatus");

            if (status != "InProgress")
                return false;

            object value = dgvSessions.CurrentRow.Cells[
                "ExpectedEndTime"].Value;

            if (value == null || value == DBNull.Value)
                return false;

            DateTime expectedEnd =
                Convert.ToDateTime(value);

            return DateTime.Now >= expectedEnd;
        }

        private void UpdateCountdown()
        {
            lblCountdown.Text = "Thời gian giữ máy: --:--";

            if (dgvBookings.CurrentRow == null)
                return;

            string status = GetCellText(
                dgvBookings.CurrentRow, "BookingStatus");

            if (status != "Pending")
            {
                lblCountdown.Text =
                    "Lượt đặt không còn ở trạng thái chờ xác nhận.";
                return;
            }

            if (!dgvBookings.Columns.Contains("ReservationExpiresAt"))
                return;

            object value = dgvBookings.CurrentRow.Cells[
                "ReservationExpiresAt"].Value;

            if (value == null || value == DBNull.Value)
                return;

            DateTime expiresAt = Convert.ToDateTime(value);
            TimeSpan remaining = expiresAt - DateTime.Now;

            if (remaining.TotalSeconds <= 0)
            {
                lblCountdown.Text = "Đã hết thời gian giữ máy.";
                return;
            }

            lblCountdown.Text =
                "Thời gian giữ máy còn: " +
                remaining.ToString(@"mm\:ss");
        }

        private string GetCellText(DataGridViewRow row, string columnName)
        {
            if (row == null ||
                !row.DataGridView.Columns.Contains(columnName))
                return "";

            object value = row.Cells[columnName].Value;

            if (value == null || value == DBNull.Value)
                return "";

            return Convert.ToString(value) ?? "";
        }

        private void RefreshAll()
        {
            if (isRefreshing)
                return;

            isRefreshing = true;

            try
            {
                LoadMachines();
                LoadBookings();
                LoadSessions();

                UpdateBookingButtons();
                UpdateSessionButtons();
                UpdateCountdown();
                UpdateActionButtons();
            }
            finally
            {
                isRefreshing = false;
            }
        }

        private void BookingTimer_Tick(object sender, EventArgs e)
        {
            UpdateCountdown();
            UpdateSessionButtons();

            timerTickCount++;

            if (timerTickCount < 5)
                return;

            timerTickCount = 0;

            try
            {
                int expiredBookings =
                    LaundryBookingDAL.ExpireReservations();

                int expiredOffers =
                    LaundryQueueDAL.ExpireOffers();

                RefreshAll();

                if (expiredBookings > 0 || expiredOffers > 0)
                {
                    lblStatus.Text =
                        "Có lượt đặt hoặc lời mời nhận máy hết hạn. Hệ thống đã cập nhật hàng chờ.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    "Chưa thể cập nhật trạng thái: " + ex.Message;
            }
        }

        private void FrmBooking_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (bookingTimer != null)
            {
                bookingTimer.Stop();
                bookingTimer.Dispose();
            }
        }
    }
}
