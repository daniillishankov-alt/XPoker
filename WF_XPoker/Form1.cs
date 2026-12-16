using XPoker;
using XPoker.Enums;
using XPoker.Models;
using XPoker.ViewModels;

namespace WF_XPoker
{
    public partial class Form1 : Form
    {
        private ViewModel _vm = new();

        private readonly Label _lblInfo = new();
        private readonly Label _lblEnhancements = new();
        private readonly Label _lblCombo = new();
        private readonly Label _lblStatus = new();
        private readonly FlowLayoutPanel _handPanel = new();
        private readonly FlowLayoutPanel _shopPanel = new();
        private readonly FlowLayoutPanel _actionPanel = new();
        private readonly Button _btnStart = new();
        private readonly Button _btnPlay = new();
        private readonly Button _btnDiscard = new();
        private readonly Button _btnClear = new();
        private readonly Button _btnQuit = new();
        private readonly Button _btnNext = new();
        private readonly Button _btnRestart = new();

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            _vm.StartRound();
            RefreshUi();
        }

        private void BuildUi()
        {
            Text = "XPoker";
            ClientSize = new Size(960, 640);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(24, 90, 55);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 190));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            _lblInfo.Dock = DockStyle.Fill;
            _lblInfo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            _lblEnhancements.Dock = DockStyle.Fill;
            _lblEnhancements.ForeColor = Color.Gainsboro;

            _handPanel.Dock = DockStyle.Fill;
            _handPanel.WrapContents = false;
            _handPanel.AutoScroll = true;
            _handPanel.Padding = new Padding(0, 10, 0, 0);

            _lblCombo.Dock = DockStyle.Fill;
            _lblCombo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _lblCombo.ForeColor = Color.Gold;

            _actionPanel.Dock = DockStyle.Fill;
            SetupButton(_btnStart, "Start round", (_, _) => { _vm.BeginRoundPlay(); RefreshUi(); });
            SetupButton(_btnPlay, "Play", (_, _) => {_vm.PlayHand(); RefreshUi(); });
            SetupButton(_btnDiscard, "Discard", (_, _) => OnDiscard());
            SetupButton(_btnClear, "Clear selection", (_, _) => { _vm.SelectCards(string.Empty); RefreshUi(); });
            SetupButton(_btnQuit, "Quit round", (_, _) => { _vm.QuitRound(); RefreshUi(); });
            SetupButton(_btnNext, "Next", (_, _) => { _vm.NextRound(); RefreshUi(); });
            SetupButton(_btnRestart, "New game", (_, _) =>
            {
                _vm = new ViewModel();
                _vm.StartRound();
                RefreshUi();
            });
            _actionPanel.Controls.AddRange(new Control[]
            {
                _btnStart, _btnPlay, _btnDiscard, _btnClear, _btnQuit, _btnNext, _btnRestart
            });

            var bottom = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _lblStatus.Dock = DockStyle.Fill;
            _lblStatus.ForeColor = Color.Khaki;
            _shopPanel.Dock = DockStyle.Fill;
            _shopPanel.AutoScroll = true;
            bottom.Controls.Add(_lblStatus, 0, 0);
            bottom.Controls.Add(_shopPanel, 0, 1);

            root.Controls.Add(_lblInfo, 0, 0);
            root.Controls.Add(_lblEnhancements, 0, 1);
            root.Controls.Add(_handPanel, 0, 2);
            root.Controls.Add(_lblCombo, 0, 3);
            root.Controls.Add(_actionPanel, 0, 4);
            root.Controls.Add(bottom, 0, 5);
            Controls.Add(root);
        }

        private static void SetupButton(Button button, string text, EventHandler onClick)
        {
            button.Text = text;
            button.Size = new Size(130, 40);
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Color.FromArgb(240, 240, 240);
            button.ForeColor = Color.Black;
            button.Click += onClick;
        }


        private void OnDiscard()
        {
            if (_vm.SelectedCardIndices.Count == 0)
            {
                _vm.SelectCards(string.Empty);
                MessageBox.Show(this, "Select cards to discard first.", "XPoker");
                return;
            }

            string indices = string.Join(" ", _vm.SelectedCardIndices.Select(i => i + 1));
            _vm.DiscardCards(indices);
            RefreshUi();
        }

        private void OnCardClick(int index)
        {
            var selected = new List<int>(_vm.SelectedCardIndices);
            if (!selected.Remove(index))
            {
                selected.Add(index);
            }

            _vm.SelectCards(string.Join(" ", selected.Select(i => i + 1)));
            RefreshUi();
        }

        private void RefreshUi()
        {
            _lblInfo.Text = $"Round {Math.Min(_vm.CurrentRound, GameConstants.MAX_ROUNDS)}   " +
                            $"Score {_vm.Score}/{_vm.TargetScore}   Hands {_vm.HandsLeft}   " +
                            $"Discards {_vm.DiscardsLeft}   Money ${_vm.Money}";
            _lblEnhancements.Text = "Enhancements: " + _vm.AppliedEnhancementsText;

            RebuildHand();
            RebuildShop();

            if (_vm.IsHandActive && _vm.CurrentEvaluation != null)
            {
                _lblCombo.Text = $"{_vm.CurrentEvaluation}: {_vm.BaseScore.chips} x {_vm.BaseScore.mult}" +
                                 $"  →  predicted {_vm.PredictedScore}";
            }
            else if (_vm.LastScoreBreakdown != null)
            {
                _lblCombo.Text = $"Last hand: {_vm.LastScoreBreakdown.TotalChips} x " +
                                 $"{_vm.LastScoreBreakdown.TotalMultiplier} = {_vm.LastScoreBreakdown.FinalScore}";
            }
            else
            {
                _lblCombo.Text = string.Empty;
            }

            string status = _vm.StatusMessage;
            if (_vm.IsGameWon)
                status = "YOU WIN THE GAME!";
            else if (_vm.IsGameOver)
                status = "GAME OVER";
            else if (_vm.IsRoundFinished && _vm.IsRoundWon)
                status = "ROUND WON!";
            _lblStatus.Text = status;

            bool active = _vm.IsHandActive && !_vm.IsGameOver;
            _btnStart.Visible = !_vm.IsHandActive && !_vm.IsRoundFinished && !_vm.IsGameOver;
            _btnPlay.Visible = _btnDiscard.Visible = _btnClear.Visible = _btnQuit.Visible = active;
            _btnDiscard.Enabled = _vm.DiscardsLeft > 0;
            _btnNext.Visible = _vm.IsRoundFinished && _vm.IsRoundWon && !_vm.IsGameOver;
            _btnRestart.Visible = _vm.IsGameOver;
        }

        private void RebuildHand()
        {
            _handPanel.SuspendLayout();
            foreach (Control c in _handPanel.Controls.Cast<Control>().ToList())
            {
                _handPanel.Controls.Remove(c);
                c.Dispose();
            }

            for (int i = 0; i < _vm.CurrentHand.Count; i++)
            {
                ICard card = _vm.CurrentHand[i];
                int index = i;
                bool selected = _vm.SelectedCardIndices.Contains(i);
                bool inCombo = _vm.ComboHandIndices.Contains(i);
                bool red = card.Suit is Suit.Hearts or Suit.Diamonds;

                (Color typeBack, string badge) = GetCardStyle(card);

                var btn = new Button
                {
                    Size = new Size(90, 130),
                    Margin = new Padding(6, selected ? 0 : 20, 6, 0),
                    Text = $"{card.GetRankStr()}\n{card.GetSuitChar()}" + (badge.Length > 0 ? $"\n{badge}" : string.Empty),
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = typeBack,
                    ForeColor = red ? Color.Crimson : Color.Black,
                    Enabled = _vm.IsHandActive
                };
                btn.FlatAppearance.BorderSize = selected || inCombo ? 4 : 1;
                btn.FlatAppearance.BorderColor = selected ? Color.Gold : inCombo ? Color.LimeGreen : Color.Gray;
                btn.Click += (_, _) => OnCardClick(index);
                _handPanel.Controls.Add(btn);
            }

            _handPanel.ResumeLayout();
        }

        private void RebuildShop()
        {
            _shopPanel.SuspendLayout();
            foreach (Control c in _shopPanel.Controls.Cast<Control>().ToList())
            {
                _shopPanel.Controls.Remove(c);
                c.Dispose();
            }

            bool shopOpen = !_vm.IsHandActive && !_vm.IsRoundFinished && !_vm.IsGameOver;
            if (shopOpen)
            {
                for (int i = 0; i < _vm.ShopItems.Count; i++)
                {
                    Enhancement item = _vm.ShopItems[i];
                    int number = i + 1;
                    var btn = new Button
                    {
                        Size = new Size(280, 90),
                        Text = $"{item.Name}  (${item.Cost})\n{item.Description}",
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(250, 235, 180),
                        ForeColor = Color.Black,
                        Enabled = _vm.Money >= item.Cost
                    };
                    btn.Click += (_, _) => { _vm.BuyShopItem(number); RefreshUi(); };
                    _shopPanel.Controls.Add(btn);
                }
            }

            _shopPanel.ResumeLayout();
        }

        private static (Color back, string badge) GetCardStyle(ICard card) => card.GetType().Name switch
        {
            "BonusCard" => (Color.FromArgb(255, 236, 160), "+10 chips"),
            "MultCard" => (Color.FromArgb(255, 190, 190), "+2 mult"),
            "GlassCard" => (Color.FromArgb(200, 235, 255), "x2 mult"),
            _ => (Color.White, string.Empty)
        };
    }
}

