using UnityEngine;

[CreateAssetMenu(menuName = "Dungeon/FloorData")]
public class FloorData : ScriptableObject
{
    [Tooltip("この階層の部屋の数（スタートとボスを含む）")]
    public int roomCount = 6;

    [Tooltip("この階層のロビー部屋（上にだけ出入口があり、(0,0) が部屋の中にあること）")]
    public Room startRoom;

    [Tooltip("この階層で出る通常部屋")]
    public Room[] normalRooms;

    [Tooltip("この階層のボス部屋")]
    public Room bossRoom;
}