using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BlackJacking
{
    public partial class Form1 : Form
    {
        Deck deck;
        List<Hand> players;
        Hand dealer;

        bool gameActive = false;
        Random rng = new Random();

        public Form1()
        {
            InitializeComponent();

            button4.Click += btnShuffle_Click;
        }

        // =========================
        // GAME SETUP (NOW YOUR MAIN PLAY BUTTON)
        // =========================
        private void StartGame()
        {
            if (deck == null)
            {
                lblStatus.Text = "Shuffle the deck first!";
                return;
            }

            // Create players only once
            if (players == null)
            {
                players = new List<Hand>();

                for (int i = 0; i < 2; i++)
                {
                    players.Add(new Hand());
                }
            }

            // Check if all players are out
            bool allOut = true;
            foreach (var p in players)
            {
                if (!p.IsOut)
                {
                    allOut = false;
                    break;
                }
            }

            if (allOut)
            {
                lblStatus.Text = "All players are out! Shuffle to restart.";
                return;
            }

            dealer = new Hand();

            // Deal cards to active players
            foreach (var p in players)
            {
                if (!p.IsOut)
                {
                    p.Clear();
                    p.Add(deck.Draw());
                    p.Add(deck.Draw());
                }
            }

            dealer.Add(deck.Draw());
            dealer.Add(deck.Draw());

            gameActive = true;

            UpdateUI(false);

            SimulatePlayers();
            DealerTurn();

            UpdateUI(true);
        }

        private void EndGame()
        {
            gameActive = false;
        }

        // =========================
        // PLAYER AI
        // =========================
        private void SimulatePlayers()
        {
            foreach (var p in players)
            {
                if (p.IsOut) continue;

                bool playing = true;

                while (playing)
                {
                    int value = p.GetValue();
                    int decision = rng.Next(100);

                    if (value >= 17)
                    {
                        playing = false;
                    }
                    else if (decision < 50)
                    {
                        p.Add(deck.Draw());

                        if (p.GetValue() > 21)
                            playing = false;
                    }
                    else
                    {
                        playing = false;
                    }
                }
            }
        }

        // =========================
        // DEALER
        // =========================
        private void DealerTurn()
        {
            while (dealer.GetValue() < 17)
            {
                dealer.Add(deck.Draw());
            }

            DetermineWinners();
        }

        // =========================
        // RESULTS
        // =========================
        private void DetermineWinners()
        {
            int dealerScore = dealer.GetValue();
            string result = "";

            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];

                if (p.IsOut)
                {
                    result += $"Player {i + 1} is OUT.\n";
                    continue;
                }

                int playerScore = p.GetValue();

                if (playerScore > 21)
                {
                    result += $"Player {i + 1} busts and is OUT.\n";
                    p.IsOut = true;
                }
                else if (dealerScore > 21 || playerScore > dealerScore)
                {
                    result += $"Player {i + 1} wins.\n";
                }
                else if (playerScore < dealerScore)
                {
                    result += $"Player {i + 1} loses and is OUT.\n";
                    p.IsOut = true;
                }
                else
                {
                    result += $"Player {i + 1} pushes.\n";
                }
            }

            lblStatus.Text = result;
            EndGame();
        }

        // =========================
        // DISPLAY
        // =========================
        private void UpdateUI(bool revealDealer)
        {
            string playerText = "";

            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];

                if (p.IsOut)
                {
                    playerText += $"PLAYER {i + 1}: OUT\n\n";
                    continue;
                }

                playerText +=
                    $"PLAYER {i + 1}:\n" +
                    p.ToString() +
                    "\nValue: " + p.GetValue() +
                    "\n\n";
            }

            lblPlayer.Text = playerText;

            if (revealDealer)
            {
                lblDealer.Text =
                    "DEALER:\n" +
                    dealer.ToString() +
                    "\nValue: " + dealer.GetValue();
            }
            else
            {
                lblDealer.Text =
                    "DEALER:\n" +
                    dealer.GetFirstCardString() +
                    "\nValue: ?";
            }
        }

        // =========================
        // BUTTONS
        // =========================

        // START = PLAY ROUND
        private void button1_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            deck = new Deck();
            deck.Shuffle();

            players = null;

            lblStatus.Text = "Deck shuffled! New game.";
        }
    }
}