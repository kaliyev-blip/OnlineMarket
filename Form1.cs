#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QRCoder;

namespace OnlineMarket
{
    public partial class Form1 : Form
    {
        private readonly List<Product> products = new List<Product>();
        private readonly List<CartItem> cart = new List<CartItem>();
        private readonly List<Order> orderHistory = new List<Order>();
        private readonly List<UserProfile> accounts = new List<UserProfile>();

        private UserProfile user;
        private string category = "Hamısı";
        private string activePromo = "";
        private bool isAdult = false;
        private int progress = 0;
        private readonly string dataFile = Path.Combine(Application.StartupPath, "data.json");
        private string receipt = "", qrText = "";
        private readonly HashSet<string> favorites = new HashSet<string>();
        private FlowLayoutPanel flowAccounts;

        public Form1()
        {
            InitializeComponent();
            flowAccounts = new FlowLayoutPanel
            {
                Name = "flowAccounts",
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Width = 320,
                Dock = DockStyle.Right
            };
            pnlAuth.Controls.Add(flowAccounts);
            LoadProducts();
            UpdateCategoryButtons();
            RenderProducts();
            RefreshCart();
            ShowScreen(pnlAuth);
            LoadData();
        }

        private void SaveData()
        {
            if (user != null)
            {
                user.Orders = orderHistory.ToList();
                user.Favorites = favorites.ToList();
                user.Photo = PhotoToText();
            }
            File.WriteAllText(dataFile, JsonSerializer.Serialize(accounts));
        }

        private void LoadData()
        {
            try
            {
                if (File.Exists(dataFile))
                    accounts.AddRange(JsonSerializer.Deserialize<List<UserProfile>>(File.ReadAllText(dataFile)));
            }
            catch
            {
                HasError("Yadda saxlanmış məlumat oxunmadı.");
            }
            RenderAccounts();
        }

        private void RenderAccounts()
        {
            ClearControls(flowAccounts);
            foreach (var acc in accounts)
                flowAccounts.Controls.Add(CreateAccountCard(acc));
            if (accounts.Count == 0)
                Lbl(flowAccounts, "Hələ hesab yoxdur.", 0, 0, 300, 40, 14, false, cMuted, ContentAlignment.MiddleCenter);
        }

        private Panel CreateAccountCard(UserProfile acc)
        {
            var row = Pnl(null, 0, 0, 296, 64, cBg);
            row.Margin = new Padding(6, 4, 6, 4);
            row.Cursor = Cursors.Hand;

            var lblName = Lbl(row, $"{acc.Name} {acc.Surname}", 12, 8, 220, 24, 14, true);
            var lblPhone = Lbl(row, acc.Phone, 12, 34, 220, 20, 12, false, cMuted);
            foreach (Control control in new Control[] { row, lblName, lblPhone })
                control.Click += (s, e) => Login(acc);

            Btn(row, "🗑", 244, 16, 40, 32, (s, e) => DeleteAccount(acc), false);
            return row;
        }

        private void Login(UserProfile acc)
        {
            user = acc;
            cart.Clear();
            orderHistory.Clear();
            orderHistory.AddRange(user.Orders);
            favorites.Clear();
            favorites.UnionWith(user.Favorites);
            TextToPhoto(user.Photo);
            isAdult = CalculateAge(user.BirthDate) >= 18;

            UpdateProfileUI();
            RefreshCart();
            RenderProducts();
            ShowScreen(pnlShop);
        }

        private bool DeleteAccount(UserProfile acc)
        {
            var answer = MessageBox.Show($"{acc.Name} {acc.Surname} hesabı silinsin?", "Hesabı sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return false;

            accounts.Remove(acc);
            SaveData();
            RenderAccounts();
            return true;
        }

        private string PhotoToText()
        {
            if (picProfile.Image == null) return null;

            using var ms = new MemoryStream();
            picProfile.Image.Save(ms, ImageFormat.Png);
            return Convert.ToBase64String(ms.ToArray());
        }

        private void TextToPhoto(string text)
        {
            picProfile.Image?.Dispose();
            picProfile.Image = null;
            if (text == null) return;

            using var ms = new MemoryStream(Convert.FromBase64String(text));
            using var img = Image.FromStream(ms);
            picProfile.Image = new Bitmap(img);
        }

        private void LoadProducts()
        {
            AddProduct("🍎", "Qırmızı alma (1 kq)", "Meyvə-Tərəvəz", 2.20m, 2.80m);
            AddProduct("🍌", "Banan (1 kq)", "Meyvə-Tərəvəz", 3.10m);
            AddProduct("🍅", "Pomidor (1 kq)", "Meyvə-Tərəvəz", 2.80m, 3.50m);
            AddProduct("🥒", "Xiyar (1 kq)", "Meyvə-Tərəvəz", 1.80m);
            AddProduct("🥕", "Yerkökü (1 kq)", "Meyvə-Tərəvəz", 1.60m);
            AddProduct("🍇", "Üzüm (1 kq)", "Meyvə-Tərəvəz", 3.50m);
            AddProduct("🥛", "Süd (1 L)", "Süd", 2.50m);
            AddProduct("🧀", "Pendir (400 q)", "Süd", 5.50m, 6.90m);
            AddProduct("🧈", "Kərə yağı (200 q)", "Süd", 5.40m);
            AddProduct("🥣", "Qatıq (500 q)", "Süd", 1.80m, 2.20m);
            AddProduct("🧃", "Meyvə şirəsi (1 L)", "İçkilər", 3.50m);
            AddProduct("🥤", "Kola (2 L)", "İçkilər", 2.40m, 2.90m);
            AddProduct("☕", "Qəhvə (200 q)", "İçkilər", 13.00m, 15.50m);
            AddProduct("💧", "Mineral su (1.5 L)", "İçkilər", 1.20m);
            AddProduct("🍫", "Şokolad", "Qəlyanaltı", 2.80m);
            AddProduct("🍪", "Peçenye", "Qəlyanaltı", 2.20m);
            AddProduct("🍿", "Popkorn", "Qəlyanaltı", 1.50m);
            AddProduct("🍬", "Konfet (300 q)", "Qəlyanaltı", 4.50m, 5.40m);
            AddProduct("🥜", "Fıstıq (200 q)", "Qəlyanaltı", 3.20m);
            AddProduct("🥐", "Kruasan", "Qəlyanaltı", 1.60m);
            AddProduct("🎁", "Şokolad Seti (2+1)", "Qəlyanaltı", 5.60m, 8.40m);
            AddProduct("🍟", "Çipsi (140 q)", "Qəlyanaltı", 2.90m);
            AddProduct("🍘", "Suxari (100 q)", "Qəlyanaltı", 1.20m);
            AddProduct("🧀", "Saçaqlı pendir (150 q)", "Qəlyanaltı", 3.80m);
            AddProduct("🍞", "Ağ çörək", "Çörək", 0.70m);
            AddProduct("🥖", "Baton", "Çörək", 0.80m);
            AddProduct("🥯", "Simit", "Çörək", 1.00m);
            AddProduct("🫓", "Lavaş", "Çörək", 1.80m);
            AddProduct("🥨", "Kraker", "Çörək", 1.40m);
            AddProduct("🧺", "Səhər Kombo Seti", "Çörək", 4.90m, 6.20m);
            AddProduct("🚬", "Winston Boz Compact", "Siqaretlər", 4.60m, 0m, true);
            AddProduct("🚬", "Winston Mentollu", "Siqaretlər", 4.60m, 0m, true);
            AddProduct("🚬", "Sobranie Ballı (Gold)", "Siqaretlər", 5.40m, 0m, true);
            AddProduct("🚬", "Qara Sobranie Nazik", "Siqaretlər", 5.10m, 0m, true);
            AddProduct("🚬", "Sobranie 2-li Set", "Siqaretlər", 10.00m, 10.80m, true);
            AddProduct("🚬", "Kent 4 Silver", "Siqaretlər", 4.80m, 0m, true);
            AddProduct("🚬", "Marlboro Touch", "Siqaretlər", 5.30m, 0m, true);
            AddProduct("🚬", "Parliament Aqua Blue", "Siqaretlər", 6.00m, 0m, true);
            AddProduct("🚬", "LD Compact", "Siqaretlər", 4.20m, 0m, true);
            AddProduct("🍺", "Xırdalan Pivə (0.5 L)", "Spirtli içkilər", 1.90m, 0m, true);
            AddProduct("🍺", "NZS Pivə (0.5 L)", "Spirtli içkilər", 1.60m, 0m, true);
            AddProduct("🍺", "Efes Pilsener (0.5 L)", "Spirtli içkilər", 2.50m, 0m, true);
            AddProduct("🍻", "Xırdalan 4-lü Set", "Spirtli içkilər", 7.20m, 7.60m, true);
            AddProduct("🍾", "Organic Araq (0.5 L)", "Spirtli içkilər", 11.50m, 0m, true);
            AddProduct("🍾", "Nemiroff De Luxe (0.5 L)", "Spirtli içkilər", 16.90m, 0m, true);
            AddProduct("🍾", "Absolut Vodka (0.7 L)", "Spirtli içkilər", 34.90m, 38.50m, true);
            AddProduct("🍾", "Beluga Noble (0.7 L)", "Spirtli içkilər", 58.00m, 0m, true);
            AddProduct("🥃", "Jägermeister (0.7 L)", "Spirtli içkilər", 44.90m, 49.00m, true);
            AddProduct("🥃", "Jameson Viski (0.7 L)", "Spirtli içkilər", 46.50m, 0m, true);
            AddProduct("🥃", "Jack Daniel's (0.7 L)", "Spirtli içkilər", 54.90m, 0m, true);
            AddProduct("🥃", "Chivas Regal 12 (0.7 L)", "Spirtli içkilər", 69.00m, 75.00m, true);
            AddProduct("🍷", "Savalan Qırmızı Şərab", "Spirtli içkilər", 14.50m, 0m, true);
        }

        private void AddProduct(string emoji, string name, string cat, decimal price, decimal oldPrice = 0m, bool isAgeRestricted = false)
        {
            products.Add(new Product
            {
                Emoji = emoji,
                Name = name,
                Category = cat,
                Price = price,
                OldPrice = oldPrice,
                IsAgeRestricted = isAgeRestricted
            });
        }

        private void ShowScreen(Panel screen)
        {
            foreach (Panel p in new[] { pnlAuth, pnlShop, pnlCheckout, pnlTracking })
                p.Visible = p == screen;
        }

        private static string Money(decimal value) => value.ToString("0.00") + " AZN";

        private static void ClearControls(Control parent)
        {
            while (parent.Controls.Count > 0) parent.Controls[0].Dispose();
        }

        private bool HasError(string error)
        {
            if (error != "") MessageBox.Show(error, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return error != "";
        }

        private void OnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        }

        private void Capitalize_TextChanged(object sender, EventArgs e)
        {
            var box = (TextBox)sender;
            if (box.Text.Length == 0 || !char.IsLower(box.Text[0])) return;

            int cursor = box.SelectionStart;
            var culture = CultureInfo.GetCultureInfo("az-Latn-AZ");
            box.Text = char.ToUpper(box.Text[0], culture) + box.Text.Substring(1);
            box.SelectionStart = cursor;
        }

        private static int CalculateAge(DateTime birthDate)
        {
            int age = DateTime.Today.Year - birthDate.Year;
            if (birthDate.Date > DateTime.Today.AddYears(-age)) age--;
            return age;
        }

        private static bool IsValidFin(string fin)
        {
            return Regex.IsMatch(fin, @"^[A-HJ-NPR-Z0-9]{7}$")
                && fin.Any(char.IsLetter)
                && fin.Any(char.IsDigit);
        }

        private string PhoneText()
        {
            return $"+994 {cmbPrefix.Text.Substring(1)} {mtbPhone.Text}";
        }

        private string ValidateRegistration()
        {
            if (txtName.Text.Trim() == "" || txtSurname.Text.Trim() == "")
                return "Ad və soyadı daxil edin.";
            if (!mtbPhone.MaskCompleted)
                return "Telefon nömrəsini tam daxil edin.";
            if (accounts.Any(a => a.Phone == PhoneText()))
                return "Bu nömrə ilə hesab artıq mövcuddur.";
            if (txtAddress.Text.Trim() == "")
                return "Ünvanı daxil edin.";
            if (!IsValidFin(txtFin.Text))
                return "FİN kod 7 simvol olmalıdır (hərf və rəqəm).";
            if (CalculateAge(dtpBirth.Value) < 14)
                return "Qeydiyyat üçün minimum yaş 14-dür.";
            if (!Regex.IsMatch(txtRegCard.Text, @"^\d{16}$"))
                return "Kart nömrəsi 16 rəqəm olmalıdır.";
            if (!Regex.IsMatch(mtbCardDate.Text, @"^(0[1-9]|1[0-2])/\d{2}$"))
                return "Kartın tarixi MM/YY formatında olmalıdır.";
            if (!Regex.IsMatch(txtCvv.Text, @"^\d{3}$"))
                return "CVV 3 rəqəm olmalıdır.";
            return "";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (HasError(ValidateRegistration())) return;

            user = new UserProfile
            {
                Name = txtName.Text.Trim(),
                Surname = txtSurname.Text.Trim(),
                Phone = PhoneText(),
                Address = txtAddress.Text.Trim(),
                Fin = txtFin.Text,
                BirthDate = dtpBirth.Value.Date,
                CardNo = txtRegCard.Text,
                CardDate = mtbCardDate.Text,
                Cvv = txtCvv.Text
            };
            accounts.Add(user);
            SaveData();
            Login(user);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SaveData();
            ResetSession();
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            if (DeleteAccount(user)) ResetSession();
        }

        private void ResetSession()
        {
            user = null;
            isAdult = false;
            activePromo = "";
            cart.Clear();
            orderHistory.Clear();
            favorites.Clear();
            picProfile.Image?.Dispose();
            picProfile.Image = null;
            foreach (var t in new TextBoxBase[] { txtName, txtSurname, mtbPhone, txtAddress, txtSearch, txtPromo, txtCardNo,
                                      txtFin, txtRegCard, mtbCardDate, txtCvv })
                t.Clear();
            dtpBirth.Value = DateTime.Today;
            cmbPrefix.SelectedIndex = 0;
            RefreshCart();
            RenderAccounts();
            ShowScreen(pnlAuth);
        }

        private void UpdateProfileUI()
        {
            lblUser.Text = $"{user.Name} {user.Surname} ({CalculateAge(user.BirthDate)} yaş)  |  Cashback: {Money(user.Cashback)}";
            chkCashback.Text = $"Cashback istifadə et ({Money(user.Cashback)})";
            chkCashback.Enabled = user.Cashback > 0m;
            chkCashback.Checked = false;
        }

        private void UpdateCategoryButtons()
        {
            foreach (var b in btnCats) SetActive(b, b.Text == category);
        }

        private void btnCat_Click(object sender, EventArgs e)
        {
            category = ((Button)sender).Text;
            UpdateCategoryButtons();
            RenderProducts();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => RenderProducts();

        private bool Matches(Product p)
        {
            bool inCategory = category == "Hamısı"
                || (category == "Endirimlər" && p.OnSale)
                || (category == "❤️ Sevimlilər" && favorites.Contains(p.Name))
                || p.Category == category;
            return inCategory && p.Name.Contains(txtSearch.Text.Trim(), StringComparison.CurrentCultureIgnoreCase);
        }

        private void RenderProducts()
        {
            flowProducts.SuspendLayout();
            ClearControls(flowProducts);
            foreach (var p in products.Where(Matches))
                flowProducts.Controls.Add(CreateCard(p));
            if (flowProducts.Controls.Count == 0)
                Lbl(flowProducts, "Məhsul tapılmadı", 0, 0, 400, 40, 15, false, cMuted);
            flowProducts.ResumeLayout();
        }

        private Panel CreateCard(Product p)
        {
            var card = Pnl(null, 0, 0, 200, 250, cCard);
            card.Margin = new Padding(8);

            var emoji = Lbl(card, p.Emoji, 0, 0, 200, 100, 46, false, cText, ContentAlignment.MiddleCenter);
            emoji.Font = new Font("Segoe UI Emoji", 46f, GraphicsUnit.Pixel);
            emoji.BackColor = cAccentLight;

            var btnFav = Btn(emoji, favorites.Contains(p.Name) ? "❤️" : "🤍", 164, 6, 30, 30, (s, e) => ToggleFavorite(p), false);
            btnFav.Font = new Font("Segoe UI Emoji", 12f, GraphicsUnit.Pixel);

            Lbl(card, p.Name, 10, 108, 180, 36, 13.5f, true);
            Lbl(card, p.IsAgeRestricted ? p.Category + " (18+)" : p.Category, 10, 146, 180, 18, 11.5f, false, cMuted);
            Lbl(card, Money(p.Price), 10, 168, 100, 26, 16, true, p.OnSale ? cSale : cText);
            if (p.OnSale)
            {
                var old = Lbl(card, Money(p.OldPrice), 112, 170, 80, 22, 12, false, cMuted);
                old.Font = new Font(old.Font, FontStyle.Strikeout);
            }
            Btn(card, "Əlavə et", 10, 202, 180, 38, (s, e) => AddToCart(p));
            return card;
        }

        private void ToggleFavorite(Product p)
        {
            if (!favorites.Remove(p.Name)) favorites.Add(p.Name);
            SaveData();
            RenderProducts();
        }

        private void picProfile_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Şəkil faylları|*.jpg;*.jpeg;*.png;*.bmp" };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var img = Image.FromFile(ofd.FileName);
                picProfile.Image?.Dispose();
                picProfile.Image = new Bitmap(img);
                SaveData();
            }
            catch
            {
                HasError("Şəkil yüklənə bilmədi.");
            }
        }

        private bool VerifyAge()
        {
            return !HasError(isAdult ? "" : "18 yaşınız tamam olmayıb. Bu məhsulu ala bilməzsiniz.");
        }

        private void AddToCart(Product p)
        {
            if (p.IsAgeRestricted && !VerifyAge()) return;

            var item = cart.FirstOrDefault(c => c.Item == p);
            if (item == null) cart.Add(new CartItem { Item = p, Qty = 1 });
            else item.Qty++;
            RefreshCart();
        }

        private void ChangeQty(CartItem c, int delta)
        {
            c.Qty += delta;
            if (c.Qty <= 0) cart.Remove(c);
            RefreshCart();
        }

        private Panel CreateCartRow(CartItem c)
        {
            var row = Pnl(null, 0, 0, 300, 56, cBg);
            row.Margin = new Padding(10, 4, 0, 4);
            Lbl(row, c.Item.Name, 8, 4, 180, 22, 12.5f, true);
            Lbl(row, Money(c.Item.Price * c.Qty), 8, 28, 180, 20, 12, false, cMuted);
            Btn(row, "-", 192, 13, 30, 30, (s, e) => ChangeQty(c, -1), false);
            Lbl(row, c.Qty.ToString(), 222, 13, 28, 30, 14, true, cText, ContentAlignment.MiddleCenter);
            Btn(row, "+", 252, 13, 30, 30, (s, e) => ChangeQty(c, 1), false);
            return row;
        }

        private decimal Subtotal() => cart.Sum(c => c.Item.Price * c.Qty);

        private decimal Discount() => activePromo == "BAKU10" ? Math.Round(Subtotal() * 0.10m, 2) : 0m;

        private decimal Delivery() => cart.Count == 0 || Subtotal() >= 20m || activePromo == "PULSUZ" ? 0m : 2m;

        private decimal CashbackUsed()
        {
            if (!chkCashback.Checked || user == null) return 0m;
            return Math.Min(user.Cashback, Subtotal() - Discount() + Delivery());
        }

        private decimal Total() => Subtotal() - Discount() + Delivery() - CashbackUsed();

        private void RefreshCart()
        {
            ClearControls(flowCart);
            foreach (var c in cart) flowCart.Controls.Add(CreateCartRow(c));
            if (cart.Count == 0)
                Lbl(flowCart, "Səbət boşdur", 0, 0, 300, 60, 14, false, cMuted, ContentAlignment.MiddleCenter);
            lblTotal.Text = $"Ara cəm: {Money(Subtotal())}";
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            cart.Clear();
            RefreshCart();
        }

        private void RefreshSummary()
        {
            lblSummary.Text =
                $"Ara cəm: {Money(Subtotal())}\n" +
                $"Endirim: -{Money(Discount())}\n" +
                $"Çatdırılma: {Money(Delivery())}\n" +
                $"Cashback: -{Money(CashbackUsed())}\n\n" +
                $"Yekun: {Money(Total())}";
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (HasError(cart.Count == 0 ? "Səbət boşdur." : "")) return;
            txtOrderAddress.Text = user.Address;
            txtCardNo.Text = user.CardNo;
            RefreshSummary();
            ShowScreen(pnlCheckout);
        }

        private void chkCashback_CheckedChanged(object sender, EventArgs e) => RefreshSummary();

        private void rbCard_CheckedChanged(object sender, EventArgs e) => txtCardNo.Enabled = rbCard.Checked;

        private void btnPromo_Click(object sender, EventArgs e)
        {
            string code = txtPromo.Text.Trim().ToUpperInvariant();
            bool valid = code == "BAKU10" || code == "PULSUZ";
            activePromo = valid ? code : "";
            if (!valid && code != "") HasError("Yanlış promo kod.");
            RefreshSummary();
        }

        private void btnBack_Click(object sender, EventArgs e) => ShowScreen(pnlShop);

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (HasError(txtOrderAddress.Text.Trim() == "" ? "Ünvanı daxil edin." : "")) return;
            if (rbCard.Checked && HasError(Regex.IsMatch(txtCardNo.Text, @"^\d{16}$") ? "" : "Kart nömrəsi 16 rəqəm olmalıdır.")) return;

            decimal total = Total();
            decimal earned = Math.Round(total * 0.03m, 2);
            user.Cashback += earned - CashbackUsed();

            string items = string.Join(", ", cart.Select(c => $"{c.Item.Name} x{c.Qty}"));
            string payment = rbCard.Checked ? "Kart" : "Nağd";
            string order = $"#{1001 + orderHistory.Count}  {DateTime.Now:dd.MM.yyyy HH:mm}\n{items}\n{payment}: {Money(total)}";
            orderHistory.Insert(0, new Order { Text = order, Items = cart.ToList() });

            lblOrderDetails.Text = $"{order}\nÜnvan: {txtOrderAddress.Text.Trim()}\nCashback: +{Money(earned)}";

            string fiscalId = Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
            receipt = $"ONLINE MARKET - E-QƏBZ\n\nFiscal ID: {fiscalId}\nMüştəri: {user.Name} {user.Surname}\n" +
                      $"Ünvan: {txtOrderAddress.Text.Trim()}\n\n{order}\nƏDV (18%): {Money(Math.Round(total * 18m / 118m, 2))}";
            qrText = $"https://onlinemarket.az/e-kassa?fiscal={fiscalId}&sum={total.ToString("0.00", CultureInfo.InvariantCulture)}";

            pnlRating.Visible = false;
            lblRating.Text = "Xidməti qiymətləndirin:";
            foreach (var b in btnStars)
            {
                b.Text = "☆";
                b.Enabled = true;
            }

            cart.Clear();
            activePromo = "";
            txtPromo.Clear();
            UpdateProfileUI();
            RefreshCart();

            SaveData();

            progress = 0;
            prgTrack.Value = 0;
            lblStatus.Text = "Sifariş təsdiqləndi";
            tmrDelivery.Start();
            ShowScreen(pnlTracking);
        }

        private void tmrDelivery_Tick(object sender, EventArgs e)
        {
            progress += 5;
            prgTrack.Value = progress;

            if (progress >= 100)
            {
                tmrDelivery.Stop();
                lblStatus.Text = "✅ Sifariş çatdırıldı. Nuş olsun!";
                pnlRating.Visible = true;
            }
            else if (progress >= 50) lblStatus.Text = "🛵 Kuryer yoldadır...";
            else if (progress >= 20) lblStatus.Text = "📦 Məhsullar hazırlanır...";
        }

        private void btnStar_Click(object sender, EventArgs e)
        {
            int rating = (int)((Button)sender).Tag;
            for (int i = 0; i < btnStars.Length; i++)
            {
                btnStars[i].Text = i < rating ? "★" : "☆";
                btnStars[i].Enabled = false;
            }
            user.Cashback += 0.50m;
            SaveData();
            UpdateProfileUI();
            lblRating.Text = "Təşəkkürlər! +0.50 AZN";
        }

        private static Bitmap CreateQr(string text)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.L);
            using var ms = new MemoryStream(new PngByteQRCode(data).GetGraphic(6));
            using var img = Image.FromStream(ms);
            return new Bitmap(img);
        }

        private void btnReceipt_Click(object sender, EventArgs e)
        {
            using var dlg = new Form
            {
                Text = "Elektron qəbz",
                ClientSize = new Size(420, 600),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };
            using var qr = CreateQr(qrText);

            Lbl(dlg, receipt, 20, 15, 380, 310, 13, false, cText, ContentAlignment.TopLeft);
            dlg.Controls.Add(new PictureBox { Location = new Point(110, 330), Size = new Size(200, 200), SizeMode = PictureBoxSizeMode.Zoom, Image = qr });
            Btn(dlg, "💾 PDF kimi saxla", 20, 540, 380, 44, (s, ev) => SavePdf(qr));
            dlg.ShowDialog(this);
        }

        private void SavePdf(Image qr)
        {
            using var sfd = new SaveFileDialog { Filter = "PDF faylı|*.pdf", FileName = "Qebz.pdf" };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var doc = new PrintDocument();
                doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                doc.PrinterSettings.PrintToFile = true;
                doc.PrinterSettings.PrintFileName = sfd.FileName;
                doc.PrintPage += (s, e) =>
                {
                    using var font = new Font("Consolas", 11f);
                    e.Graphics.DrawString(receipt, font, Brushes.Black, new RectangleF(50, 50, 700, 750));
                    e.Graphics.DrawImage(qr, 50, 820, 200, 200);
                };
                doc.Print();
                MessageBox.Show("Qəbz yadda saxlanıldı.");
            }
            catch
            {
                HasError("PDF yaradıla bilmədi.");
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (HasError(orderHistory.Count == 0 ? "Hələ sifariş yoxdur." : "")) return;

            using var dlg = new Form
            {
                Text = "Sifariş tarixçəsi",
                ClientSize = new Size(500, 500),
                StartPosition = FormStartPosition.CenterParent
            };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
            dlg.Controls.Add(flow);

            foreach (var order in orderHistory)
            {
                var card = Pnl(flow, 0, 0, 460, 180, cCard);
                Lbl(card, order.Text, 10, 8, 440, 120, 13, false, cText, ContentAlignment.TopLeft);
                Btn(card, "🔄 Təkrar sifariş", 10, 134, 440, 38, (s, ev) =>
                {
                    RepeatOrder(order);
                    dlg.Close();
                });
            }
            dlg.ShowDialog(this);
        }

        private void RepeatOrder(Order order)
        {
            cart.Clear();
            foreach (var c in order.Items)
            {
                var product = products.First(p => p.Name == c.Item.Name);
                cart.Add(new CartItem { Item = product, Qty = c.Qty });
            }
            RefreshCart();
        }
    }

    public class Product
    {
        public string Emoji { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal OldPrice { get; set; }
        public bool IsAgeRestricted { get; set; }
        public bool OnSale => OldPrice > Price;
    }

    public class CartItem
    {
        public Product Item { get; set; }
        public int Qty { get; set; }
    }

    public class Order
    {
        public string Text { get; set; }
        public List<CartItem> Items { get; set; }
    }

    public class UserProfile
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public decimal Cashback { get; set; }
        public string Fin { get; set; }
        public DateTime BirthDate { get; set; }
        public string CardNo { get; set; }
        public string CardDate { get; set; }
        [JsonIgnore]
        public string Cvv { get; set; }
        public string Photo { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
        public List<string> Favorites { get; set; } = new List<string>();
    }
}