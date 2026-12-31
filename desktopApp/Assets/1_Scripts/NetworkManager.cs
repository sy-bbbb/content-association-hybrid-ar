using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

/// <summary>
/// Connects this app to Photon and joins the room shared by the desktop, HMD and phone apps.
/// Each app identifies itself to the others through its Photon nickname.
/// </summary>
public class NetworkManager : MonoBehaviourPunCallbacks
{
    [Header("Network Settings")]
    [SerializeField] private AppDeviceType device;

    private const int MAX_PLAYER_COUNT = 3;
    private const string ROOM_NAME = "myRoom";
    public const string HMD_NICKNAME = "hmd";

    void Start()
    {
        PhotonNetwork.NetworkingClient.AppId = PhotonNetwork.PhotonServerSettings.AppSettings.AppIdRealtime;
        PhotonNetwork.NetworkingClient.AppVersion = Application.version;

        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.NickName = device.ToString();
            PhotonNetwork.ConnectUsingSettings();
        }
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("connected");
        RoomOptions roomOptions = new RoomOptions
        {
            MaxPlayers = MAX_PLAYER_COUNT,
            IsOpen = true,
            IsVisible = true
        };
        PhotonNetwork.JoinOrCreateRoom(ROOM_NAME, roomOptions, TypedLobby.Default);
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.Log($"failed to join room: error code = {returnCode}, msg = {message}");
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        PhotonNetwork.ReconnectAndRejoin();
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("joined room");
    }
}
