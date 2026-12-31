namespace Games.Application.GroupHuntPlaying;

// The part of a hunt a run shows: its name and the photo of every station, ordered by number.
public sealed record RunHuntDto(string Name, List<RunStationDto> Stations);
