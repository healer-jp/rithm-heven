using Godot;

public partial class AudioManager : Node
{
	private AudioStreamPlayer2D player;

	public bool IsPlaying => player != null && player.Playing;

	public override void _Ready()
	{
		player = GetNodeOrNull<AudioStreamPlayer2D>("AudioStreamPlayer2D");
	}

	public void PlaySong()
	{
		if (player == null)
			return;

		player.Stop();
		player.Play();
	}

	public void StopSong()
	{
		if (player != null)
			player.Stop();
	}

	public int GetSongTimeMs()
	{
		if (player == null || !player.Playing)
			return 0;

		double playbackSeconds = player.GetPlaybackPosition();
		double mixedSeconds = playbackSeconds + AudioServer.GetTimeSinceLastMix() - AudioServer.GetOutputLatency();
		return Mathf.Max(0, Mathf.RoundToInt((float)(mixedSeconds * 1000.0)));
	}
}
