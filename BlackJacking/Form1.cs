using System;
using System.Windows.Forms;

namespace BlackJacking;

public partial class Form1 : Form
{
    Deck deck;
    Hand player;
    Hand dealer;
    bool gameActive = false;

    public Form1()
    {
        InitializeComponent();

        // Hook up missing buttons
        button4.Click += btnShuffle_Click;
        button5.Click += btnDeal_Click;
    }

    // =========================
    // GAME SETUP
    // =========================
    private void StartGame()
    {
        if (deck == null)
        {
            lblStatus.Text = "Shuffle the deck first!";
            return;
        }

        player = new Hand();
        dealer = new Hand();

        // Initial deal
        player.Add(deck.Draw());
        player.Add(deck.Draw());

        dealer.Add(deck.Draw());
        dealer.Add(deck.Draw());

        gameActive = true;

        UpdateUI(false);
        lblStatus.Text = "Game started!";
    }

    private void EndGame()
    {
        gameActive = false;
    }

    // =========================
    // DISPLAY
    // =========================
    private void UpdateUI(bool revealDealer)
    {
        // PLAYER
        lblPlayer.Text =
            "PLAYER:\n" +
            player.ToString() +
            "\nValue: " + player.GetValue();

        // DEALER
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

    // START
    private void button1_Click(object sender, EventArgs e)
    {
        StartGame();
    }

    // EXIT
    private void button2_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }

    // HIT
    private void btnHit_Click(object sender, EventArgs e)
    {
        if (!gameActive)
        {
            lblStatus.Text = "Start a game first!";
            return;
        }

        player.Add(deck.Draw());

        if (player.GetValue() > 21)
        {
            UpdateUI(true);
            lblStatus.Text = "Bust! You lose.";
            EndGame();
        }
        else
        {
            UpdateUI(false);
            lblStatus.Text = "You hit.";
        }
    }

    // STAND
    private void btnStand_Click(object sender, EventArgs e)
    {
        if (!gameActive)
        {
            lblStatus.Text = "Start a game first!";
            return;
        }

        while (dealer.GetValue() < 17)
        {
            dealer.Add(deck.Draw());
        }

        int playerScore = player.GetValue();
        int dealerScore = dealer.GetValue();

        string result;

        if (dealerScore > 21 || playerScore > dealerScore)
            result = "You win!";
        else if (playerScore < dealerScore)
            result = "Dealer wins!";
        else
            result = "Push (tie)!";

        UpdateUI(true);
        lblStatus.Text = result;

        EndGame();
    }

    // SHUFFLE
    private void btnShuffle_Click(object sender, EventArgs e)
    {
        deck = new Deck();
        deck.Shuffle();
        lblStatus.Text = "Deck shuffled!";
    }

    // DEAL
    private void btnDeal_Click(object sender, EventArgs e)
    {
        StartGame();
    }
}