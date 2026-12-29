namespace RealmForge.Shared.DTOs
{
	///	<summary>
	///	A scene ready to start: the map to show, the handout to reveal (HandoutFull: in place of the map), the encounter to
	///	start on the map and the sound scene to play. Note: for the masters only.
	///	</summary>
	public record CampaignSceneDto(Guid Id, string Name, string Note, Guid? MapId, Guid? HandoutId, bool HandoutFull, Guid? EncounterId, Guid? SoundSceneId);
}
