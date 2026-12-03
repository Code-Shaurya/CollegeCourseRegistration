using System;
using System.Drawing;
using System.Windows.Forms;
using CollegeCourseRegistration.Models;
using CollegeCourseRegistration.Services;

namespace CollegeCourseRegistration
{
    public class MainForm : Form
    {
        private enum StatusKind
        {
            Info,
            Success,
            Warning,
            Error
        }

        private static readonly Color PageBackground = Color.FromArgb(244, 246, 249);
        private static readonly Color SurfaceBackground = Color.White;
        private static readonly Color HeaderBackground = Color.FromArgb(27, 54, 93);
        private static readonly Color HeaderSubtext = Color.FromArgb(203, 214, 230);
        private static readonly Color BorderColor = Color.FromArgb(216, 224, 234);
        private static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);
        private static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);
        private static readonly Color PrimaryButtonColor = Color.FromArgb(31, 78, 121);
        private static readonly Color DangerTextColor = Color.FromArgb(180, 35, 24);
        private static readonly Color DangerSurfaceColor = Color.FromArgb(254, 242, 242);
        private static readonly Color DangerBorderColor = Color.FromArgb(254, 202, 202);
        private static readonly Color SuccessTextColor = Color.FromArgb(6, 95, 70);
        private static readonly Color SuccessSurfaceColor = Color.FromArgb(236, 253, 243);
        private static readonly Color SuccessBorderColor = Color.FromArgb(167, 243, 208);
        private static readonly Color WarningTextColor = Color.FromArgb(146, 64, 14);
        private static readonly Color WarningSurfaceColor = Color.FromArgb(255, 251, 235);
        private static readonly Color WarningBorderColor = Color.FromArgb(252, 211, 77);
        private static readonly Color InfoSurfaceColor = Color.FromArgb(238, 242, 246);
        private static readonly Color GridHeaderBackground = Color.FromArgb(238, 242, 246);
        private static readonly Color GridAlternateRow = Color.FromArgb(248, 250, 252);
        private static readonly Color GridSelectionBackground = Color.FromArgb(220, 232, 245);
        private static readonly Font BoldCellFont = new Font("Segoe UI", 9f, FontStyle.Bold);

        private readonly IRegistrationService registrationService;

        private TextBox txtStudentName = null!;
        private TextBox txtRollNumber = null!;
        private Label lblHeaderSummary = null!;
        private TabControl tabMain = null!;
        private TabPage tabRegistrations = null!;
        private DataGridView dgvCourses = null!;
        private DataGridView dgvRegistrations = null!;
        private Label lblSelectedCourse = null!;
        private Label lblRegStudentInfo = null!;
        private Label lblRegistrationsSummary = null!;
        private Label lblSelectedRegistrations = null!;
        private Button btnRegister = null!;
        private Button btnCancelRegistration = null!;
        private Panel pnlStatus = null!;
        private Label lblStatus = null!;
        private Color currentStatusBorderColor = BorderColor;

        public MainForm(IRegistrationService registrationService)
        {
            this.registrationService = registrationService ?? throw new ArgumentNullException(nameof(registrationService));

            InitializeWindowProperties();
            BuildLayout();
            LoadCourseCatalogueGrid();
            LoadStudentRegistrationsGrid();
            UpdateHeaderSummary();
            SetStatusMessage("Enter your student name and roll number, then select one or more courses to register.", StatusKind.Info);
            Shown += OnFormShown;
        }

        private void InitializeWindowProperties()
        {
            Text = "College Course Registration System";
            ClientSize = new Size(1040, 700);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageBackground;
            ForeColor = TextPrimary;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        }

        private void BuildLayout()
        {
            TableLayoutPanel rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = PageBackground,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88f));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));

            rootLayout.Controls.Add(BuildHeaderPanel(), 0, 0);
            rootLayout.Controls.Add(BuildStudentDetailsPanel(), 0, 1);
            rootLayout.Controls.Add(BuildMainTabs(), 0, 2);
            rootLayout.Controls.Add(BuildStatusBar(), 0, 3);

            Controls.Add(rootLayout);
        }

        private Panel BuildHeaderPanel()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = HeaderBackground,
                Padding = new Padding(20, 10, 20, 10),
                Margin = new Padding(0)
            };

            TableLayoutPanel headerGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = HeaderBackground
            };
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70f));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
            headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));
            headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));

            Label lblTitle = new Label
            {
                Text = "College Course Registration System",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            Label lblSubtitle = new Label
            {
                Text = "Academic Enrollment Portal  •  Offline In-Memory Session",
                Dock = DockStyle.Fill,
                ForeColor = HeaderSubtext,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                TextAlign = ContentAlignment.TopLeft
            };

            lblHeaderSummary = new Label
            {
                Text = "Registered: 0 / 5",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            headerGrid.Controls.Add(lblTitle, 0, 0);
            headerGrid.Controls.Add(lblSubtitle, 0, 1);
            headerGrid.Controls.Add(lblHeaderSummary, 1, 0);
            headerGrid.SetRowSpan(lblHeaderSummary, 2);

            header.Controls.Add(headerGrid);
            return header;
        }

        private Panel BuildStudentDetailsPanel()
        {
            Panel wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 6),
                Margin = new Padding(0),
                BackColor = PageBackground
            };

            Panel card = CreateBorderedCardPanel();
            card.Padding = new Padding(16, 10, 16, 10);

            TableLayoutPanel detailsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2,
                BackColor = SurfaceBackground
            };

            detailsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
            detailsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16f));
            detailsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26f));
            detailsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
            detailsGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
            detailsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Label lblName = new Label
            {
                Text = "Student Name",
                Dock = DockStyle.Fill,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };

            Label lblRoll = new Label
            {
                Text = "Roll Number",
                Dock = DockStyle.Fill,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };

            txtStudentName = new TextBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                PlaceholderText = "e.g., Aarav Sharma",
                MaxLength = 60
            };
            txtStudentName.TextChanged += OnStudentInfoChanged;

            txtRollNumber = new TextBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                PlaceholderText = "e.g., CS24-014",
                MaxLength = 25
            };
            txtRollNumber.TextChanged += OnStudentInfoChanged;

            Label lblHint = new Label
            {
                Text = "Max 5 courses per roll number",
                Dock = DockStyle.Fill,
                ForeColor = TextSecondary,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleRight
            };

            detailsGrid.Controls.Add(lblName, 0, 0);
            detailsGrid.Controls.Add(lblRoll, 2, 0);
            detailsGrid.Controls.Add(txtStudentName, 0, 1);
            detailsGrid.Controls.Add(txtRollNumber, 2, 1);
            detailsGrid.Controls.Add(lblHint, 3, 1);

            card.Controls.Add(detailsGrid);
            wrapper.Controls.Add(card);
            return wrapper;
        }

        private Control BuildMainTabs()
        {
            Panel wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 4, 16, 8),
                Margin = new Padding(0),
                BackColor = PageBackground
            };

            tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Padding = new Point(16, 6)
            };
            tabMain.SelectedIndexChanged += OnTabChanged;

            tabRegistrations = BuildRegistrationsTab();
            tabMain.TabPages.Add(BuildCatalogueTab());
            tabMain.TabPages.Add(tabRegistrations);

            wrapper.Controls.Add(tabMain);
            return wrapper;
        }

        private TabPage BuildCatalogueTab()
        {
            TabPage tab = new TabPage("Course Catalogue")
            {
                BackColor = SurfaceBackground,
                Padding = new Padding(14, 12, 14, 12),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = SurfaceBackground
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));

            Label lblCatalogueHeader = new Label
            {
                Text = "Available Courses — Select one or more courses (Ctrl/Shift+click) and click Register.",
                Dock = DockStyle.Fill,
                ForeColor = TextSecondary,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };

            dgvCourses = CreateStyledGrid();
            ConfigureCatalogueGridColumns();
            dgvCourses.SelectionChanged += OnCourseSelectionChanged;
            dgvCourses.CellFormatting += OnCatalogueCellFormatting;

            Panel actionBar = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = SurfaceBackground
            };

            lblSelectedCourse = new Label
            {
                Text = "Selected courses: 0",
                Dock = DockStyle.Fill,
                ForeColor = TextSecondary,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            btnRegister = new Button
            {
                Text = "Register Selected Courses",
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(16, 0, 16, 0),
                MinimumSize = new Size(225, 38),
                BackColor = PrimaryButtonColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += OnRegisterClicked;

            actionBar.Controls.Add(lblSelectedCourse);
            actionBar.Controls.Add(btnRegister);

            layout.Controls.Add(lblCatalogueHeader, 0, 0);
            layout.Controls.Add(dgvCourses, 0, 1);
            layout.Controls.Add(actionBar, 0, 2);

            tab.Controls.Add(layout);
            return tab;
        }

        private TabPage BuildRegistrationsTab()
        {
            TabPage tab = new TabPage("My Registrations")
            {
                BackColor = SurfaceBackground,
                Padding = new Padding(14, 12, 14, 12),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = SurfaceBackground
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));

            Panel studentSectionWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 0, 8),
                BackColor = SurfaceBackground
            };

            Panel studentCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = GridAlternateRow,
                Padding = new Padding(12, 6, 12, 6)
            };
            studentCard.Paint += (sender, e) =>
            {
                using Pen borderPen = new Pen(BorderColor, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0, studentCard.Width - 1, studentCard.Height - 1);
            };

            TableLayoutPanel studentHeaderLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = GridAlternateRow
            };
            studentHeaderLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            studentHeaderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));
            studentHeaderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));

            lblRegStudentInfo = new Label
            {
                Text = "Active Student: Not entered",
                Dock = DockStyle.Fill,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            lblRegistrationsSummary = new Label
            {
                Text = "Enter your name and roll number above to view registered courses.",
                Dock = DockStyle.Fill,
                ForeColor = TextSecondary,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            studentHeaderLayout.Controls.Add(lblRegStudentInfo, 0, 0);
            studentHeaderLayout.Controls.Add(lblRegistrationsSummary, 0, 1);
            studentCard.Controls.Add(studentHeaderLayout);
            studentSectionWrapper.Controls.Add(studentCard);

            dgvRegistrations = CreateStyledGrid();
            ConfigureRegistrationsGridColumns();
            dgvRegistrations.SelectionChanged += OnRegistrationsSelectionChanged;

            Panel actionBar = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = SurfaceBackground
            };

            lblSelectedRegistrations = new Label
            {
                Text = "Selected courses: 0",
                Dock = DockStyle.Fill,
                ForeColor = TextSecondary,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            btnCancelRegistration = new Button
            {
                Text = "Cancel Selected Courses",
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(16, 0, 16, 0),
                MinimumSize = new Size(220, 38),
                BackColor = DangerSurfaceColor,
                ForeColor = DangerTextColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancelRegistration.FlatAppearance.BorderColor = DangerBorderColor;
            btnCancelRegistration.FlatAppearance.BorderSize = 1;
            btnCancelRegistration.Click += OnCancelRegistrationClicked;

            actionBar.Controls.Add(lblSelectedRegistrations);
            actionBar.Controls.Add(btnCancelRegistration);

            layout.Controls.Add(studentSectionWrapper, 0, 0);
            layout.Controls.Add(dgvRegistrations, 0, 1);
            layout.Controls.Add(actionBar, 0, 2);

            tab.Controls.Add(layout);
            return tab;
        }

        private Panel BuildStatusBar()
        {
            Panel wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 16, 12),
                Margin = new Padding(0),
                BackColor = PageBackground
            };

            pnlStatus = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = InfoSurfaceColor,
                Padding = new Padding(12, 4, 12, 4)
            };
            pnlStatus.Paint += (sender, e) =>
            {
                using Pen borderPen = new Pen(currentStatusBorderColor, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0, pnlStatus.Width - 1, pnlStatus.Height - 1);
            };

            lblStatus = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9.25f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false
            };

            pnlStatus.Controls.Add(lblStatus);
            wrapper.Controls.Add(pnlStatus);
            return wrapper;
        }

        private Panel CreateBorderedCardPanel()
        {
            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = SurfaceBackground
            };
            panel.Paint += (sender, e) =>
            {
                using Pen borderPen = new Pen(BorderColor, 1);
                e.Graphics.DrawRectangle(borderPen, 0, 0, panel.Width - 1, panel.Height - 1);
            };
            return panel;
        }

        private DataGridView CreateStyledGrid()
        {
            DataGridView grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = SurfaceBackground,
                BorderStyle = BorderStyle.FixedSingle,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = BorderColor,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AllowUserToOrderColumns = false,
                ReadOnly = true,
                MultiSelect = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            };

            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridHeaderBackground,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                SelectionBackColor = GridHeaderBackground,
                SelectionForeColor = TextPrimary,
                Padding = new Padding(6, 0, 6, 0),
                Alignment = DataGridViewContentAlignment.MiddleLeft
            };

            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = SurfaceBackground,
                ForeColor = TextPrimary,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                SelectionBackColor = GridSelectionBackground,
                SelectionForeColor = TextPrimary,
                Padding = new Padding(6, 0, 6, 0)
            };

            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = GridAlternateRow,
                ForeColor = TextPrimary,
                SelectionBackColor = GridSelectionBackground,
                SelectionForeColor = TextPrimary,
                Padding = new Padding(6, 0, 6, 0)
            };

            return grid;
        }

        private void ConfigureCatalogueGridColumns()
        {
            dgvCourses.Columns.Clear();

            DataGridViewTextBoxColumn titleCol = CreateTextColumn("Title", "Course Title", 220, DataGridViewAutoSizeColumnMode.Fill);
            titleCol.FillWeight = 58f;

            DataGridViewTextBoxColumn formatCol = CreateTextColumn("Format", "Format & Venue", 160, DataGridViewAutoSizeColumnMode.Fill);
            formatCol.FillWeight = 42f;

            dgvCourses.Columns.Add(CreateTextColumn("Code", "Code", 70, DataGridViewAutoSizeColumnMode.AllCells));
            dgvCourses.Columns.Add(titleCol);
            dgvCourses.Columns.Add(CreateTextColumn("Type", "Type", 66, DataGridViewAutoSizeColumnMode.AllCells));
            dgvCourses.Columns.Add(formatCol);
            dgvCourses.Columns.Add(CreateTextColumn("Instructor", "Instructor", 135, DataGridViewAutoSizeColumnMode.AllCells));
            dgvCourses.Columns.Add(CreateCenteredColumn("Credits", "Credits", 68, DataGridViewAutoSizeColumnMode.AllCells));
            dgvCourses.Columns.Add(CreateCenteredColumn("Seats", "Open Seats", 112, DataGridViewAutoSizeColumnMode.AllCells));
        }

        private void ConfigureRegistrationsGridColumns()
        {
            dgvRegistrations.Columns.Clear();

            DataGridViewTextBoxColumn titleCol = CreateTextColumn("Title", "Course Title", 240, DataGridViewAutoSizeColumnMode.Fill);
            titleCol.FillWeight = 60f;

            DataGridViewTextBoxColumn formatCol = CreateTextColumn("Format", "Format & Venue", 170, DataGridViewAutoSizeColumnMode.Fill);
            formatCol.FillWeight = 40f;

            dgvRegistrations.Columns.Add(CreateTextColumn("Code", "Code", 70, DataGridViewAutoSizeColumnMode.AllCells));
            dgvRegistrations.Columns.Add(titleCol);
            dgvRegistrations.Columns.Add(CreateTextColumn("Type", "Type", 66, DataGridViewAutoSizeColumnMode.AllCells));
            dgvRegistrations.Columns.Add(formatCol);
            dgvRegistrations.Columns.Add(CreateCenteredColumn("Credits", "Credits", 68, DataGridViewAutoSizeColumnMode.AllCells));
            dgvRegistrations.Columns.Add(CreateTextColumn("RegisteredAt", "Registered On", 120, DataGridViewAutoSizeColumnMode.AllCells));
        }

        private static DataGridViewTextBoxColumn CreateTextColumn(
            string name,
            string headerText,
            int width,
            DataGridViewAutoSizeColumnMode autoSizeMode)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = headerText,
                Width = width,
                MinimumWidth = Math.Min(width, 60),
                AutoSizeMode = autoSizeMode,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
        }

        private static DataGridViewTextBoxColumn CreateCenteredColumn(
            string name,
            string headerText,
            int width,
            DataGridViewAutoSizeColumnMode autoSizeMode = DataGridViewAutoSizeColumnMode.None)
        {
            DataGridViewTextBoxColumn column = CreateTextColumn(name, headerText, width, autoSizeMode);
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            return column;
        }

        private void LoadCourseCatalogueGrid()
        {
            dgvCourses.Rows.Clear();

            Course[] courses = registrationService.GetAllCourses();
            for (int i = 0; i < courses.Length; i++)
            {
                Course course = courses[i];
                dgvCourses.Rows.Add(
                    course.CourseCode,
                    course.Title,
                    course.CourseType,
                    course.GetFormatDescription(),
                    course.Instructor,
                    course.Credits,
                    course.GetSeatsDisplay()
                );
            }

            dgvCourses.ClearSelection();
            dgvCourses.CurrentCell = null;
            UpdateSelectedCourseLabel();
        }

        private void LoadStudentRegistrationsGrid()
        {
            dgvRegistrations.Rows.Clear();

            string rollNumber = txtRollNumber.Text.Trim();
            Registration[] studentRegistrations = registrationService.GetStudentRegistrations(rollNumber);

            for (int i = 0; i < studentRegistrations.Length; i++)
            {
                Registration reg = studentRegistrations[i];
                dgvRegistrations.Rows.Add(
                    reg.CourseCode,
                    reg.CourseTitle,
                    reg.CourseType,
                    reg.FormatDescription,
                    reg.Credits,
                    reg.RegisteredAt.ToString("dd MMM, HH:mm")
                );
            }

            dgvRegistrations.ClearSelection();
            dgvRegistrations.CurrentCell = null;
            UpdateSelectedRegistrationsLabel();
            UpdateRegistrationsSummaryLabel(rollNumber, studentRegistrations);
        }

        private void UpdateRegistrationsSummaryLabel(string rollNumber, Registration[] studentRegistrations)
        {
            if (string.IsNullOrWhiteSpace(rollNumber))
            {
                lblRegStudentInfo.Text = "Active Student: Not entered";
                lblRegistrationsSummary.Text = "Enter your name and roll number above to view registered courses.";
                return;
            }

            string enteredName = txtStudentName.Text.Trim();
            string displayName = !string.IsNullOrWhiteSpace(enteredName)
                ? enteredName
                : (studentRegistrations.Length > 0 ? studentRegistrations[0].StudentName : "(Name not entered)");

            int totalCredits = registrationService.GetStudentTotalCredits(rollNumber);
            lblRegStudentInfo.Text = $"Student: {displayName}   •   Roll Number: {rollNumber}";
            lblRegistrationsSummary.Text =
                $"Registered Courses: {studentRegistrations.Length} of {registrationService.MaxCoursesPerStudent}   •   Total Credits: {totalCredits}";
        }

        private void UpdateHeaderSummary()
        {
            string rollNumber = txtRollNumber.Text.Trim();
            int count = registrationService.GetStudentRegistrationCount(rollNumber);
            lblHeaderSummary.Text = $"Registered: {count} / {registrationService.MaxCoursesPerStudent}";
            tabRegistrations.Text = $"My Registrations ({count})";
        }

        private void UpdateSelectedCourseLabel()
        {
            lblSelectedCourse.Text = FormatSelectionSummary(
                dgvCourses,
                "Selected courses: 0 (Ctrl/Shift+click to select multiple)");
        }

        private void UpdateSelectedRegistrationsLabel()
        {
            lblSelectedRegistrations.Text = FormatSelectionSummary(
                dgvRegistrations,
                "Selected courses: 0 (Ctrl/Shift+click to select multiple)");
        }

        private static string FormatSelectionSummary(DataGridView grid, string emptyText)
        {
            DataGridViewRow[] selectedRows = GetSelectedRowsSortedByIndex(grid);
            if (selectedRows.Length == 0)
            {
                return emptyText;
            }

            if (selectedRows.Length == 1)
            {
                string code = selectedRows[0].Cells["Code"].Value?.ToString() ?? string.Empty;
                string title = selectedRows[0].Cells["Title"].Value?.ToString() ?? string.Empty;
                return $"1 course selected: {code} — {title}";
            }

            string[] codes = new string[selectedRows.Length];
            for (int i = 0; i < selectedRows.Length; i++)
            {
                codes[i] = selectedRows[i].Cells["Code"].Value?.ToString() ?? string.Empty;
            }

            return $"{selectedRows.Length} courses selected: {string.Join(", ", codes)}";
        }

        private static DataGridViewRow[] GetSelectedRowsSortedByIndex(DataGridView grid)
        {
            int count = grid.SelectedRows.Count;
            DataGridViewRow[] rows = new DataGridViewRow[count];
            for (int i = 0; i < count; i++)
            {
                rows[i] = grid.SelectedRows[i];
            }

            for (int i = 1; i < count; i++)
            {
                DataGridViewRow current = rows[i];
                int j = i - 1;
                while (j >= 0 && rows[j].Index > current.Index)
                {
                    rows[j + 1] = rows[j];
                    j--;
                }

                rows[j + 1] = current;
            }

            return rows;
        }

        private static string[] GetSelectedGridCourseCodes(DataGridView grid)
        {
            DataGridViewRow[] selectedRows = GetSelectedRowsSortedByIndex(grid);
            string[] codes = new string[selectedRows.Length];

            for (int i = 0; i < selectedRows.Length; i++)
            {
                codes[i] = selectedRows[i].Cells["Code"].Value?.ToString() ?? string.Empty;
            }

            return codes;
        }

        private void SetStatusMessage(string message, StatusKind kind)
        {
            lblStatus.Text = message;

            switch (kind)
            {
                case StatusKind.Success:
                    pnlStatus.BackColor = SuccessSurfaceColor;
                    lblStatus.ForeColor = SuccessTextColor;
                    currentStatusBorderColor = SuccessBorderColor;
                    break;
                case StatusKind.Warning:
                    pnlStatus.BackColor = WarningSurfaceColor;
                    lblStatus.ForeColor = WarningTextColor;
                    currentStatusBorderColor = WarningBorderColor;
                    break;
                case StatusKind.Error:
                    pnlStatus.BackColor = DangerSurfaceColor;
                    lblStatus.ForeColor = DangerTextColor;
                    currentStatusBorderColor = DangerBorderColor;
                    break;
                default:
                    pnlStatus.BackColor = InfoSurfaceColor;
                    lblStatus.ForeColor = TextPrimary;
                    currentStatusBorderColor = BorderColor;
                    break;
            }

            pnlStatus.Invalidate();
        }

        private void OnRegisterClicked(object? sender, EventArgs e)
        {
            Student student = new Student(txtStudentName.Text, txtRollNumber.Text);
            if (!student.HasCompleteDetails())
            {
                SetStatusMessage("Please enter both your student name and roll number before registering.", StatusKind.Error);
                if (string.IsNullOrWhiteSpace(txtStudentName.Text))
                {
                    txtStudentName.Focus();
                }
                else
                {
                    txtRollNumber.Focus();
                }

                return;
            }

            string[] selectedCourseCodes = GetSelectedGridCourseCodes(dgvCourses);
            if (selectedCourseCodes.Length == 0)
            {
                SetStatusMessage("Please select one or more courses from the catalogue first.", StatusKind.Error);
                return;
            }

            BatchOperationResult result = registrationService.RegisterCourses(student, selectedCourseCodes);

            LoadCourseCatalogueGrid();
            LoadStudentRegistrationsGrid();
            UpdateHeaderSummary();

            if (result.SucceededCount > 0 && result.SkippedCount == 0)
            {
                SetStatusMessage(result.SummaryMessage, StatusKind.Success);
            }
            else if (result.SucceededCount > 0 && result.SkippedCount > 0)
            {
                SetStatusMessage(result.SummaryMessage, StatusKind.Warning);
            }
            else
            {
                SetStatusMessage(result.SummaryMessage, StatusKind.Error);
            }
        }

        private void OnCancelRegistrationClicked(object? sender, EventArgs e)
        {
            string rollNumber = txtRollNumber.Text.Trim();
            if (string.IsNullOrWhiteSpace(rollNumber))
            {
                SetStatusMessage("Please enter your roll number to manage registrations.", StatusKind.Error);
                txtRollNumber.Focus();
                return;
            }

            string[] selectedCourseCodes = GetSelectedGridCourseCodes(dgvRegistrations);
            if (selectedCourseCodes.Length == 0)
            {
                SetStatusMessage("Please select one or more registered courses to cancel.", StatusKind.Error);
                return;
            }

            string displayName = string.IsNullOrWhiteSpace(txtStudentName.Text)
                ? rollNumber
                : $"{txtStudentName.Text.Trim()} ({rollNumber})";

            string courseWord = selectedCourseCodes.Length == 1 ? "course" : "courses";
            string seatWord = selectedCourseCodes.Length == 1 ? "seat" : "seats";
            string prompt =
                $"Cancel {selectedCourseCodes.Length} selected {courseWord} ({string.Join(", ", selectedCourseCodes)})?\n\n" +
                $"Student: {displayName}\n" +
                $"This will release {selectedCourseCodes.Length} {seatWord} back to the course catalogue.";

            DialogResult confirmation = MessageBox.Show(
                this,
                prompt,
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
            {
                SetStatusMessage("Cancellation aborted. No registrations were changed.", StatusKind.Info);
                return;
            }

            BatchOperationResult result = registrationService.CancelRegistrations(rollNumber, selectedCourseCodes);

            LoadCourseCatalogueGrid();
            LoadStudentRegistrationsGrid();
            UpdateHeaderSummary();

            if (result.SucceededCount > 0 && result.SkippedCount == 0)
            {
                SetStatusMessage(result.SummaryMessage, StatusKind.Success);
            }
            else if (result.SucceededCount > 0 && result.SkippedCount > 0)
            {
                SetStatusMessage(result.SummaryMessage, StatusKind.Warning);
            }
            else
            {
                SetStatusMessage(result.SummaryMessage, StatusKind.Error);
            }
        }

        private void OnCourseSelectionChanged(object? sender, EventArgs e)
        {
            UpdateSelectedCourseLabel();
        }

        private void OnRegistrationsSelectionChanged(object? sender, EventArgs e)
        {
            UpdateSelectedRegistrationsLabel();
        }

        private void OnStudentInfoChanged(object? sender, EventArgs e)
        {
            LoadStudentRegistrationsGrid();
            UpdateHeaderSummary();
            UpdateStatusForStudentContext();
        }

        private void UpdateStatusForStudentContext()
        {
            string name = txtStudentName.Text.Trim();
            string rollNumber = txtRollNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(rollNumber))
            {
                SetStatusMessage("Enter your student name and roll number, then select a course to register.", StatusKind.Info);
                return;
            }

            int count = registrationService.GetStudentRegistrationCount(rollNumber);
            SetStatusMessage(
                $"Active student: {name} ({rollNumber}) — {count} of {registrationService.MaxCoursesPerStudent} registered courses.",
                StatusKind.Info);
        }

        private void OnTabChanged(object? sender, EventArgs e)
        {
            if (tabMain.SelectedIndex == 1)
            {
                LoadStudentRegistrationsGrid();
            }
        }

        private void OnFormShown(object? sender, EventArgs e)
        {
            dgvCourses.ClearSelection();
            dgvCourses.CurrentCell = null;
            dgvRegistrations.ClearSelection();
            dgvRegistrations.CurrentCell = null;
            UpdateSelectedCourseLabel();
            UpdateSelectedRegistrationsLabel();
        }

        private void OnCatalogueCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvCourses.Columns[e.ColumnIndex].Name == "Seats" && e.Value != null)
            {
                string valueText = e.Value.ToString() ?? string.Empty;
                if (valueText.StartsWith("Full", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle!.ForeColor = DangerTextColor;
                    e.CellStyle.Font = BoldCellFont;
                }
            }
        }
    }
}
