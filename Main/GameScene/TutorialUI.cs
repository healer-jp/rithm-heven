using Godot;

public partial class TutorialUI : Control
{
	private RichTextLabel textLabel;
	private Label arrow;
	private Timer timer;
	private GameManager gameManager;

	[Export]
	private string[] tutorialTexts =
	{
		"Rhythm Heaven MVP",
		"Press Space or click when HIT appears.",
		"Perfect, Good, and Miss decide your score.",
		"Reach the clear score after one song!"
	};

	private int textIndex;
	private string currentText = "";
	private bool typing;
	private bool finished;

	public override void _Ready()
	{
		textLabel = GetNode<RichTextLabel>("Panel/RichTextLabel");
		arrow = GetNode<Label>("Panel/Label");
		timer = GetNode<Timer>("Timer");
		gameManager = GetNode<GameManager>("../../GameManager");

		timer.Timeout += OnTimerTimeout;
		gameManager.StateChanged += OnStateChanged;
		arrow.Hide();
		Hide();
		OnStateChanged((byte)gameManager.State);
	}

	private void OnStateChanged(byte state)
	{
		if (state == (byte)GameStates.TUTORIAL_TEXT)
		{
			Show();
			textIndex = 0;
			ShowText(tutorialTexts[textIndex]);
		}
		else
		{
			Hide();
		}
	}

	private void ShowText(string text)
	{
		currentText = text;
		textLabel.Text = text;
		textLabel.VisibleCharacters = 0;
		typing = true;
		finished = false;
		arrow.Hide();
		timer.Start();
	}

	private void OnTimerTimeout()
	{
		if (textLabel.VisibleCharacters < currentText.Length)
		{
			textLabel.VisibleCharacters++;
			return;
		}

		timer.Stop();
		typing = false;
		finished = true;
		arrow.Show();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!Visible || !IsAdvanceInput(@event))
			return;

		if (typing)
		{
			timer.Stop();
			textLabel.VisibleCharacters = currentText.Length;
			typing = false;
			finished = true;
			arrow.Show();
		}
		else if (finished)
		{
			NextText();
		}

		GetViewport().SetInputAsHandled();
	}

	private void NextText()
	{
		textIndex++;

		if (textIndex >= tutorialTexts.Length)
		{
			Hide();
			gameManager.StartTutorialPlay();
			return;
		}

		ShowText(tutorialTexts[textIndex]);
	}

	public override void _Process(double delta)
	{
		if (finished)
			arrow.Visible = (Time.GetTicksMsec() / 300) % 2 == 0;
	}

	private static bool IsAdvanceInput(InputEvent @event)
	{
		if (@event.IsActionPressed("rhythm") || @event.IsActionPressed("ui_accept"))
			return true;

		if (@event is InputEventMouseButton mouseButton)
			return mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed;

		return @event is InputEventScreenTouch screenTouch && screenTouch.Pressed;
	}
}
