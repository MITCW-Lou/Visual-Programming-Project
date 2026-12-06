
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VisualProgrammingProject.DAL;
using VisualProgrammingProject.Models;

namespace VisualProgrammingProject.Forms
{
    public class FrmLaundryQueue : Form
    {
        private DataGridView dgvQueue;
        private Button btnJoin;
        private Button btnConfirm;
        private Button btnCancel;
        private Button btnRefresh;
        private Label lblStatus;

        private System.Windows.Forms.Timer refreshTimer;
        private int timerTicks = 0;
        private bool isLoading = false;

        public FrmLaundryQueue()
        {
            InitializeUI();

            if (Session.TenantID == null ||
                Session.TenantID.Value <= 0)
            {
                btnJoin.Enabled = false;
                btnConfirm.Enabled = false;
                btnCancel.Enabled = false;

                lblStatus.Text =
                    "Tài khoản chưa được liên kết với hồ sơ người thuê.";
                return;
            }

            LoadQueue();

            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 1000;
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void InitializeUI()
        {
            Text = "Hàng chờ máy giặt";
            Size = new Size(1050, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label title = new Label()
            {
                Text = "HÀNG CHỜ MÁY GIẶT",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 65, 100),
                Location = new Point(30, 20),
                AutoSize = true
            };

            Label subtitle = new Label()
            {
                Text = "Đăng ký một lần, hệ thống tự động phân máy theo thứ tự",
                ForeColor = Color.Gray,
                Location = new Point(33, 65),
                AutoSize = true
            };

            Controls.Add(title);
            Controls.Add(subtitle);

            GroupBox group = new GroupBox()
            {
                Text = "Đăng ký hàng chờ",
                Location = new Point(30, 110),
                Size = new Size(970, 135),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label instruction = new Label()
            {
                Text =
                    "Khi tất cả máy đều bận, bạn có thể đăng ký chờ.\n" +
                    "Người đăng ký trước sẽ được ưu tiên nhận máy khi có máy trống.",
                Location = new Point(25, 35),
                Size = new Size(650, 55),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 10)
            };

            btnJoin = new Button()
            {
                Text = "ĐĂNG KÝ XẾP HÀNG",
                Location = new Point(700, 42),
                Size = new Size(230, 42),
                BackColor = Color.FromArgb(40, 120, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnJoin.Click += BtnJoin_Click;

            group.Controls.Add(instruction);
            group.Controls.Add(btnJoin);
            Controls.Add(group);

            Label lblQueue = new Label()
            {
                Text = "TRẠNG THÁI HÀNG CHỜ CỦA TÔI",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(30, 270),
                AutoSize = true,
                ForeColor = Color.FromArgb(35, 65, 100)
            };

            Controls.Add(lblQueue);

            dgvQueue = new DataGridView()
            {
                Location = new Point(30, 310),
                Size = new Size(970, 230),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                AutoGenerateColumns = true
            };

            dgvQueue.SelectionChanged += DgvQueue_SelectionChanged;
            dgvQueue.CellFormatting += DgvQueue_CellFormatting;

            Controls.Add(dgvQueue);

            lblStatus = new Label()
            {
                Text = "Bạn chưa có lượt xếp hàng.",
                Location = new Point(30, 555),
                Size = new Size(970, 35),
                ForeColor = Color.FromArgb(35, 100, 150),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            Controls.Add(lblStatus);

            btnConfirm = new Button()
            {
                Text = "XÁC NHẬN ĐÃ ĐẾN MÁY",
                Location = new Point(30, 600),
                Size = new Size(245, 42),
                BackColor = Color.FromArgb(35, 150, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            btnConfirm.Click += BtnConfirm_Click;

            btnCancel = new Button()
            {
                Text = "HỦY LƯỢT CHỜ",
                Location = new Point(290, 600),
                Size = new Size(180, 42),
                BackColor = Color.FromArgb(210, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };

            btnCancel.Click += BtnCancel_Click;

            btnRefresh = new Button()
            {
                Text = "LÀM MỚI",
                Location = new Point(485, 600),
                Size = new Size(130, 42),
                BackColor = Color.FromArgb(90, 100, 115),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnRefresh.Click += (s, e) => RefreshData();

            Controls.AddRange(new Control[]
            {
                btnConfirm,
                btnCancel,
                btnRefresh
            });
        }

        private string GetStatusDisplay(string status)
        {
            switch (status)
            {
                case "Waiting":
                    return "Đang chờ";

                case "Offered":
                    return "Được mời nhận máy";

                case "Cancelled":
                    return "Đã hủy";

                case "Completed":
                    return "Đã hoàn tất";

                default:
                    return status;
            }
        }

        private void DgvQueue_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvQueue.Columns[e.ColumnIndex].Name == "QueueStatus" &&
                e.Value != null)
            {
                e.Value = GetStatusDisplay(
                    Convert.ToString(e.Value) ?? "");

                e.FormattingApplied = true;
            }
        }

        private void LoadQueue()
        {
            if (isLoading)
                return;

            isLoading = true;

            try
            {
                if (Session.TenantID == null ||
                    Session.TenantID.Value <= 0)
                {
                    dgvQueue.DataSource = null;
                    btnJoin.Enabled = false;
                    btnConfirm.Enabled = false;
                    btnCancel.Enabled = false;

                    lblStatus.Text =
                        "Tài khoản chưa được liên kết với hồ sơ người thuê.";

                    return;
                }

                DataTable dt = LaundryQueueDAL.GetByTenant(
                    Session.TenantID.Value);

                dgvQueue.DataSource = dt;

                SetHeader("QueueID", "Mã hàng chờ");
                SetHeader("MachineName", "Máy được phân");
                SetHeader("QueueStatus", "Trạng thái");
                SetHeader("CreatedAt", "Thời điểm đăng ký");
                SetHeader("OfferedAt", "Thời điểm được mời");
                SetHeader("OfferExpiresAt", "Hạn xác nhận");

                UpdateSelectedQueue();
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    "Không tải được hàng chờ: " + ex.Message;
            }
            finally
            {
                isLoading = false;
            }
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (dgvQueue.Columns.Contains(columnName))
                dgvQueue.Columns[columnName].HeaderText = headerText;
        }

        private void BtnJoin_Click(object sender, EventArgs e)
        {
            if (Session.TenantID == null)
            {
                MessageBox.Show(
                    "Không tìm thấy thông tin người thuê!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Bạn muốn đăng ký vào hàng chờ máy giặt?\n\n" +
                "Hệ thống sẽ tự động phân máy khi có máy trống.\n" +
                "Bạn không cần chọn máy hoặc thời gian trước.",
                "Xác nhận đăng ký",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                string result = LaundryQueueDAL.JoinQueue(
                    Session.TenantID.Value);

                MessageBox.Show(
                    result,
                    "Thông báo hàng chờ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đăng ký hàng chờ: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (dgvQueue.CurrentRow == null ||
                Session.TenantID == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn lượt được mời!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int queueID = Convert.ToInt32(
                dgvQueue.CurrentRow.Cells["QueueID"].Value);

            string status = GetCellText(
                dgvQueue.CurrentRow, "QueueStatus");

            if (status != "Offered")
            {
                MessageBox.Show(
                    "Lượt này chưa được hệ thống mời nhận máy!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult condition = MessageBox.Show(
                "Hãy kiểm tra tình trạng máy giặt:\n\n" +
                "YES - Lồng giặt đã trống hoặc cửa máy mở được.\n\n" +
                "NO - Máy còn đồ và cửa chưa mở được, chu trình cũ vẫn đang chạy.\n\n" +
                "CANCEL - Quay lại.",
                "Xác nhận tình trạng máy",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (condition == DialogResult.Cancel)
                return;

            string arrivalCondition =
                condition == DialogResult.Yes
                ? "READY"
                : "PREVIOUS_WASH_RUNNING";

            try
            {
                string result = LaundryQueueDAL.ConfirmOffer(
                    queueID,
                    Session.TenantID.Value,
                    arrivalCondition);

                MessageBox.Show(
                    result,
                    "Xác nhận nhận máy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xác nhận nhận máy: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                RefreshData();
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (dgvQueue.CurrentRow == null ||
                Session.TenantID == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn lượt cần hủy!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int queueID = Convert.ToInt32(
                dgvQueue.CurrentRow.Cells["QueueID"].Value);

            DialogResult confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy lượt này?",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int result = LaundryQueueDAL.Cancel(
                    queueID,
                    Session.TenantID.Value);

                if (result > 0)
                {
                    MessageBox.Show(
                        "Đã hủy lượt thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Không thể hủy lượt này. Có thể lượt đã được xử lý.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể hủy lượt: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DgvQueue_SelectionChanged(object sender, EventArgs e)
        {
            if (!isLoading)
                UpdateSelectedQueue();
        }

        private void UpdateSelectedQueue()
        {
            btnConfirm.Enabled = false;
            btnCancel.Enabled = false;

            if (dgvQueue.CurrentRow == null ||
                dgvQueue.CurrentRow.DataBoundItem == null ||
                !dgvQueue.Columns.Contains("QueueStatus"))
            {
                lblStatus.Text = "Bạn chưa có lượt xếp hàng.";
                return;
            }

            string status = GetCellText(
                dgvQueue.CurrentRow, "QueueStatus");

            if (status == "Waiting")
            {
                btnCancel.Enabled = true;

                lblStatus.Text =
                    "Bạn đang trong hàng chờ. Hệ thống sẽ tự động phân máy khi có máy trống.";
            }
            else if (status == "Offered")
            {
                if (!dgvQueue.Columns.Contains("OfferExpiresAt"))
                {
                    lblStatus.Text =
                        "Bạn đã được mời nhận máy nhưng chưa có thông tin hạn xác nhận.";
                    return;
                }

                object expiresValue =
                    dgvQueue.CurrentRow.Cells["OfferExpiresAt"].Value;

                if (expiresValue == null ||
                    expiresValue == DBNull.Value)
                {
                    lblStatus.Text =
                        "Bạn đã được mời nhận máy nhưng chưa xác định được hạn xác nhận.";
                    return;
                }

                DateTime expiresAt =
                    Convert.ToDateTime(expiresValue);

                TimeSpan remaining =
                    expiresAt - DateTime.Now;

                if (remaining.TotalSeconds <= 0)
                {
                    lblStatus.Text =
                        "Lời mời có thể đã hết hạn. Hệ thống đang cập nhật hàng chờ.";
                    return;
                }

                btnConfirm.Enabled = true;
                btnCancel.Enabled = true;

                int minutes = (int)remaining.TotalMinutes;
                int seconds = remaining.Seconds;

                lblStatus.Text =
                    "BẠN ĐÃ ĐƯỢC MỜI NHẬN MÁY! Thời gian còn lại: " +
                    minutes.ToString("00") + ":" +
                    seconds.ToString("00");
            }
            else
            {
                lblStatus.Text =
                    "Trạng thái lượt: " + GetStatusDisplay(status);
            }
        }

        private string GetCellText(
            DataGridViewRow row,
            string columnName)
        {
            if (row == null ||
                !row.DataGridView.Columns.Contains(columnName))
                return "";

            object value = row.Cells[columnName].Value;

            if (value == null || value == DBNull.Value)
                return "";

            return Convert.ToString(value) ?? "";
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            UpdateSelectedQueue();

            timerTicks++;

            if (timerTicks < 10)
                return;

            timerTicks = 0;

            try
            {
                int expiredOffers = LaundryQueueDAL.ExpireOffers();

                LoadQueue();

                if (expiredOffers > 0)
                {
                    lblStatus.Text =
                        "Có lời mời nhận máy hết hạn. Hệ thống đã xử lý và cập nhật hàng chờ.";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    "Chưa thể cập nhật hàng chờ: " + ex.Message;
            }
        }

        private void RefreshData()
        {
            try
            {
                LaundryQueueDAL.ExpireOffers();
                LoadQueue();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi làm mới hàng chờ: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (refreshTimer != null)
            {
                refreshTimer.Stop();
                refreshTimer.Dispose();
            }

            base.OnFormClosed(e);
        }
    }
}
