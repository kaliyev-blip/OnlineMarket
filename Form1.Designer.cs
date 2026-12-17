#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OnlineMarket
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private readonly Color cBg = ColorTranslator.FromHtml("#F4F6F9");
        private readonly Color cCard = Color.White;
        private readonly Color cText = ColorTranslator.FromHtml("#1E293B");
        private readonly Color cMuted = ColorTranslator.FromHtml("#64748B");
        private readonly Color cAccent = ColorTranslator.FromHtml("#2563EB");
        private readonly Color cAccentLight = ColorTranslator.FromHtml("#DBEAFE");
        private readonly Color cSale = ColorTranslator.FromHtml("#DC2626");

        private Panel pnlAuth, pnlShop, pnlCheckout, pnlTracking;
        private TextBox txtName, txtSurname, txtAddress;
        private TextBox txtFin, txtRegCard, txtCvv;
        private MaskedTextBox mtbPhone, mtbCardDate;
        private ComboBox cmbPrefix;
        private DateTimePicker dtpBirth;
        private TextBox txtSearch, txtOrderAddress, txtCardNo, txtPromo;
        private FlowLayoutPanel flowProducts, flowCart;
        private Button[] btnCats, btnStars;
        private PictureBox picProfile;
        private Panel pnlRating;
        private Label lblRating;
        private Label lblUser, lblTotal, lblSummary, lblStatus, lblOrderDetails;
        private CheckBox chkCashback;
        private RadioButton rbCard, rbCash;
        private ProgressBar prgTrack;
        private System.Windows.Forms.Timer tmrDelivery;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            Text = "Online Market";
            ClientSize = new Size(1200, 740);
            MinimumSize = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = cBg;
            Font = new Font("Segoe UI", 13f, GraphicsUnit.Pixel);

            tmrDelivery = new System.Windows.Forms.Timer(components) { Interval = 500 };
            tmrDelivery.Tick += tmrDelivery_Tick;

            BuildAuthScreen();
            BuildShopScreen();
            BuildCheckoutScreen();
            BuildTrackingScreen();
        }

        private void BuildAuthScreen()
        {
            pnlAuth = Screen();
            var card = CenterCard(pnlAuth, 460, 620);

            Lbl(card, "🛒 Online Market", 28, 20, 404, 36, 24, true, cAccent, ContentAlignment.MiddleCenter);

            Lbl(card, "Ad", 28, 76, 196, 20, 12.5f, true);
            txtName = Txt(card, 28, 98, 196);
            txtName.TextChanged += Capitalize_TextChanged;
            Lbl(card, "Soyad", 236, 76, 196, 20, 12.5f, true);
            txtSurname = Txt(card, 236, 98, 196);
            txtSurname.TextChanged += Capitalize_TextChanged;

            Lbl(card, "Telefon", 28, 146, 404, 20, 12.5f, true);
            Lbl(card, "+994", 28, 168, 50, 26, 14, true);
            cmbPrefix = new ComboBox { Location = new Point(80, 168), Width = 76, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPrefix.Items.AddRange(new[] { "010", "050", "051", "055", "060", "070", "077", "099" });
            cmbPrefix.SelectedIndex = 0;
            card.Controls.Add(cmbPrefix);
            mtbPhone = Mtb(card, 164, 168, 268, "000-00-00");

            Lbl(card, "Çatdırılma ünvanı", 28, 216, 404, 20, 12.5f, true);
            txtAddress = Txt(card, 28, 238, 404);

            Lbl(card, "FİN kod", 28, 286, 196, 20, 12.5f, true);
            txtFin = Txt(card, 28, 308, 196, 7, "5AB12CD");
            txtFin.CharacterCasing = CharacterCasing.Upper;

            Lbl(card, "Doğum tarixi", 236, 286, 196, 20, 12.5f, true);
            dtpBirth = new DateTimePicker
            {
                Location = new Point(236, 308),
                Width = 196,
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today
            };
            card.Controls.Add(dtpBirth);

            Lbl(card, "Kart nömrəsi", 28, 356, 404, 20, 12.5f, true);
            txtRegCard = Txt(card, 28, 378, 404, 16, "4169738812345678");
            txtRegCard.KeyPress += OnlyDigits_KeyPress;

            Lbl(card, "Bitmə tarixi", 28, 426, 196, 20, 12.5f, true);
            mtbCardDate = Mtb(card, 28, 448, 196, @"00\/00");

            Lbl(card, "CVV", 236, 426, 196, 20, 12.5f, true);
            txtCvv = Txt(card, 236, 448, 196, 3, "123");
            txtCvv.PasswordChar = '•';
            txtCvv.KeyPress += OnlyDigits_KeyPress;

            Btn(card, "Qeydiyyatdan keç", 28, 508, 404, 46, btnRegister_Click);
            Lbl(card, "🎁 3% cashback • 20 AZN+ pulsuz çatdırılma", 28, 574, 404, 24, 12, false, cMuted, ContentAlignment.MiddleCenter);
        }

        private void BuildShopScreen()
        {
            pnlShop = Screen();

            flowProducts = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12) };

            var pnlCart = Pnl(null, 0, 0, 340, 620, cCard);
            pnlCart.Dock = DockStyle.Right;

            var header = Pnl(null, 0, 0, 340, 50, cCard);
            header.Dock = DockStyle.Top;
            Lbl(header, "🛒 Səbət", 14, 10, 200, 30, 18, true);
            Btn(header, "Təmizlə", 240, 10, 86, 30, btnClearCart_Click, false);

            var bottom = Pnl(null, 0, 0, 340, 100, cCard);
            bottom.Dock = DockStyle.Bottom;
            lblTotal = Lbl(bottom, "", 14, 8, 312, 30, 16, true, cAccent);
            Btn(bottom, "Sifarişi rəsmiləşdir", 14, 44, 312, 44, btnCheckout_Click);

            flowCart = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = cCard
            };
            pnlCart.Controls.Add(flowCart);
            pnlCart.Controls.Add(bottom);
            pnlCart.Controls.Add(header);

            var top = Pnl(null, 0, 0, 1200, 110, cCard);
            top.Dock = DockStyle.Top;
            Lbl(top, "🛒 Online Market", 18, 12, 200, 36, 22, true, cAccent);
            txtSearch = Txt(top, 230, 15, 260, 80, "Məhsul axtar...");
            txtSearch.TextChanged += txtSearch_TextChanged;
            picProfile = new PictureBox { Location = new Point(500, 10), Size = new Size(40, 40), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, Cursor = Cursors.Hand };
            picProfile.Click += picProfile_Click;
            top.Controls.Add(picProfile);
            lblUser = Lbl(top, "", 546, 15, 404, 30, 13, true);
            Btn(top, "📜 Sifarişlərim", 960, 14, 130, 32, btnHistory_Click, false);
            Btn(top, "🚪 Çıxış", 1096, 14, 86, 32, btnLogout_Click, false);

            var flowCats = new FlowLayoutPanel
            {
                Location = new Point(14, 60),
                Size = new Size(1170, 44),
                BackColor = cCard
            };
            top.Controls.Add(flowCats);

            string[] cats = { "Hamısı", "❤️ Sevimlilər", "Endirimlər", "Meyvə-Tərəvəz", "Süd", "İçkilər", "Qəlyanaltı", "Çörək", "Siqaretlər", "Spirtli içkilər" };
            btnCats = new Button[cats.Length];
            for (int i = 0; i < cats.Length; i++)
                btnCats[i] = Btn(flowCats, cats[i], 0, 0, 108, 34, btnCat_Click, false);

            pnlShop.Controls.Add(flowProducts);
            pnlShop.Controls.Add(pnlCart);
            pnlShop.Controls.Add(top);
        }

        private void BuildCheckoutScreen()
        {
            pnlCheckout = Screen();
            var card = CenterCard(pnlCheckout, 540, 640);

            Lbl(card, "Sifarişin rəsmiləşdirilməsi", 24, 18, 492, 32, 22, true, cAccent);

            Lbl(card, "Çatdırılma ünvanı", 24, 62, 492, 20, 12.5f, true);
            txtOrderAddress = Txt(card, 24, 84, 492);

            rbCard = new RadioButton { Text = "💳 Bank kartı", Location = new Point(24, 128), Size = new Size(160, 26), Checked = true };
            rbCash = new RadioButton { Text = "💵 Nağd", Location = new Point(200, 128), Size = new Size(160, 26) };
            rbCard.CheckedChanged += rbCard_CheckedChanged;
            card.Controls.Add(rbCard);
            card.Controls.Add(rbCash);

            Lbl(card, "Kart nömrəsi (16 rəqəm)", 24, 164, 492, 20, 12.5f, true);
            txtCardNo = Txt(card, 24, 186, 492, 16);
            txtCardNo.KeyPress += OnlyDigits_KeyPress;

            Lbl(card, "Promo kod (BAKU10, PULSUZ)", 24, 230, 492, 20, 12.5f, true);
            txtPromo = Txt(card, 24, 252, 346, 20);
            Btn(card, "Tətbiq et", 380, 250, 136, 32, btnPromo_Click, false);

            chkCashback = new CheckBox { Location = new Point(24, 298), Size = new Size(492, 26) };
            chkCashback.CheckedChanged += chkCashback_CheckedChanged;
            card.Controls.Add(chkCashback);

            lblSummary = Lbl(card, "", 24, 336, 492, 160, 15, true, cText, ContentAlignment.TopLeft);

            Btn(card, "✅ Sifarişi təsdiqlə", 24, 520, 492, 46, btnConfirm_Click);
            Btn(card, "← Mağazaya qayıt", 24, 576, 492, 40, btnBack_Click, false);
        }

        private void BuildTrackingScreen()
        {
            pnlTracking = Screen();
            var card = CenterCard(pnlTracking, 600, 520);

            lblStatus = Lbl(card, "", 24, 24, 552, 34, 20, true, cAccent, ContentAlignment.MiddleCenter);
            prgTrack = new ProgressBar { Location = new Point(24, 76), Size = new Size(552, 24) };
            card.Controls.Add(prgTrack);

            lblOrderDetails = Lbl(card, "", 24, 120, 552, 210, 13.5f, false, cText, ContentAlignment.TopLeft);
            pnlRating = Pnl(card, 24, 336, 552, 60, cCard);
            lblRating = Lbl(pnlRating, "", 0, 10, 250, 40, 14, true);
            btnStars = new Button[5];
            for (int i = 0; i < 5; i++)
            {
                btnStars[i] = Btn(pnlRating, "☆", 260 + i * 58, 8, 50, 44, btnStar_Click, false);
                btnStars[i].Tag = i + 1;
            }

            Btn(card, "🧾 Qəbz (QR / PDF)", 24, 406, 552, 44, btnReceipt_Click, false);
            Btn(card, "🛒 Yeni sifariş ver", 24, 460, 552, 46, btnBack_Click);
        }

        private Panel Screen()
        {
            var p = Pnl(this, 0, 0, 1200, 740, cBg);
            p.Dock = DockStyle.Fill;
            return p;
        }

        private Panel CenterCard(Panel parent, int w, int h)
        {
            var p = Pnl(parent, (1200 - w) / 2, (740 - h) / 2, w, h, cCard);
            p.Anchor = AnchorStyles.None;
            return p;
        }

        private Panel Pnl(Control parent, int x, int y, int w, int h, Color bg)
        {
            var p = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = bg };
            parent?.Controls.Add(p);
            return p;
        }

        private Label Lbl(Control parent, string text, int x, int y, int w, int h, float size, bool bold = false, Color? color = null, ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            var l = new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel),
                ForeColor = color ?? cText,
                TextAlign = align
            };
            parent?.Controls.Add(l);
            return l;
        }

        private TextBox Txt(Control parent, int x, int y, int w, int maxLength = 200, string placeholder = "")
        {
            var t = new TextBox
            {
                Location = new Point(x, y),
                Width = w,
                MaxLength = maxLength,
                PlaceholderText = placeholder,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 13.5f, GraphicsUnit.Pixel)
            };
            parent?.Controls.Add(t);
            return t;
        }

        private MaskedTextBox Mtb(Control parent, int x, int y, int w, string mask)
        {
            var m = new MaskedTextBox
            {
                Location = new Point(x, y),
                Width = w,
                Mask = mask,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 13.5f, GraphicsUnit.Pixel)
            };
            parent.Controls.Add(m);
            return m;
        }

        private Button Btn(Control parent, string text, int x, int y, int w, int h, EventHandler click, bool primary = true)
        {
            var b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold, GraphicsUnit.Pixel)
            };
            SetActive(b, primary);
            b.Click += click;
            parent?.Controls.Add(b);
            return b;
        }

        private void SetActive(Button b, bool active)
        {
            b.BackColor = active ? cAccent : cBg;
            b.ForeColor = active ? Color.White : cText;
            b.FlatAppearance.BorderSize = active ? 0 : 1;
        }
    }
}