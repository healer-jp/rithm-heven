using Godot;
using System;

public partial class ScoreManager : Node
{
	private GameManager manager;
	private int perfect;
	private int bad;
	private int miss;
	private JudgeManager judge;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		manager = GetNode<GameManager>("../../GameManager");
		perfect = 0;
		bad = 0;
		miss = 0;
		judge = GetNode<JudgeManager>("../JudgeManager");
		judge.Judged += OnJudged;
		manager.StateChanged += OnStateChanged;
	}
	private void OnJudged(int type)
	{
		if(type == 0)perfect++;
		if(type == 1)bad++;
		if(type == 2)miss++;//3hakaraburi
	}
	private void OnStateChanged(byte state){
		if(state == (byte)GameStates.RESULT)
		{
			GD.Print($"perfect:{perfect} bad:{bad}miss:{miss}");
		}
	}
}
