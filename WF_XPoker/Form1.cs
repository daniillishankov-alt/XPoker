using XPoker.Models;
using XPoker.ViewModels;

namespace WF_XPoker
{
    public partial class Form1 : Form
    {
        private ViewModel _vm = new();

        public Form1()
        {
            InitializeComponent();
            _vm.StartRound();
            UpdateView();
        }

        private void UpdateView()
        {
            bool active = _vm.IsHandActive;
            bool won = _vm.IsRoundFinished && _vm.IsRoundWon;

            PlaysLabel.Text = $"Plays: {_vm.HandsLeft}";
            DiscardsLabel.Text = $"Discards: {(active ? _vm.DiscardsLeft : 0)}";
            RoundLabel.Text = $"Round: {_vm.CurrentRound}";
            ScoreLable.Text = $"Score: {_vm.Score}";
            TargetLabel.Text = $"Target: {_vm.TargetScore}";
            PredictedLabel.Text = active && _vm.CurrentEvaluation != null
                ? $"Expected: {_vm.PredictedScore} ({_vm.CurrentEvaluation.Rank})"
                : "Expected: 0";

            flowLayoutPanel1.SuspendLayout();
            foreach (Control old in flowLayoutPanel1.Controls.Cast<Control>().ToList())
            {
                flowLayoutPanel1.Controls.Remove(old);
                old.Dispose();
            }
            for (int i = 0; i < _vm.CurrentHand.Count; i++)
            {
                CardControl card = new()
                {
                    Card = _vm.CurrentHand[i],
                    Selected = _vm.SelectedCardIndices.Contains(i),
                    InCombo = _vm.SelectedCardIndices.Count > 0 && _vm.ComboHandIndices.Contains(i),
                    Tag = i,
                    Enabled = active
                };
                card.Click += Card_Click;
                flowLayoutPanel1.Controls.Add(card);
            }
            flowLayoutPanel1.ResumeLayout();

            PlayButton.Text = _vm.IsGameOver ? "New game" : won ? "Next round" : active ? "Play" : "Start round";
            DiscardButton.Enabled = active;
            QuitButton.Enabled = active;

            string status = _vm.StatusMessage;
            if (_vm.LastScoreBreakdown is { } b)
            {
                status += $"\nLast hand: {b.TotalChips} chips x {b.TotalMultiplier} = {b.FinalScore}";
            }
            if (_vm.IsGameWon)
            {
                status += "\nYou won the game!";
            }
            else if (_vm.IsGameOver)
            {
                status += "\nGame over.";
            }
            StatusLabel.Text = status.Trim();
        }

        private string SelectedNumbers() => string.Join(" ",
            flowLayoutPanel1.Controls.OfType<CardControl>().Where(c => c.Selected).Select(c => (int)c.Tag! + 1));

        private void Card_Click(object? sender, EventArgs e)
        {
            if (sender is not CardControl clicked)
            {
                return;
            }

            clicked.Selected = !clicked.Selected;
            _vm.SelectCards(SelectedNumbers());
            UpdateView();
        }

        private void PlayButton_Click(object? sender, EventArgs e)
        {
            if (_vm.IsGameOver)
            {
                _vm = new ViewModel();
                _vm.StartRound();
            }
            else if (_vm.IsHandActive)
            {
                _vm.PlayHand();
            }
            else
            {
                if (_vm.IsRoundFinished && _vm.IsRoundWon)
                {
                    _vm.NextRound();
                }
                if (!_vm.IsGameOver)
                {
                    _vm.BeginRoundPlay();
                }
            }
            UpdateView();
        }

        private void DiscardButton_Click(object? sender, EventArgs e)
        {
            _vm.DiscardCards(SelectedNumbers());
            UpdateView();
        }

        private void QuitButton_Click(object? sender, EventArgs e)
        {
            _vm.QuitRound();
            UpdateView();
        }
    }
}
