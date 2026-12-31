using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using UnityEngine;

/// <summary>
/// Connects this app to Photon and joins the room shared by the desktop, HMD and phone apps.
/// Each app identifies itself to the others through its Photon nickname. The phone also
/// reconnects when the app returns to the foreground or the refresh button is pressed.
/// </summary>
public class NetworkManager : MonoBehaviourPunCallbacks
{
    private const int MAX_PLAYER_COUNT = 3;
    private const string ROOM_NAME = "myRoom";
    private const float RECONNECT_DELAY_SECONDS = 0.5f;
    public const string HMD_NICKNAME = "hmd";
    public const string DESKTOP_NICKNAME = "desktop";

    [SerializeField] private AppDeviceType device;

    public bool isRefreshing = false;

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

    #region Refresh Functionality
    /// <summary>Drops the connection and joins the room again. Wired to the refresh button in the scene.</summary>
    public void RefreshConnection()
    {
        if (isRefreshing) return;
        isRefreshing = true;

        if (PhotonNetwork.IsConnected)
            PhotonNetwork.Disconnect(); // OnDisconnected then reconnects
        else
            StartCoroutine(DelayedConnect());
    }

    private IEnumerator DelayedConnect()
    {
        yield return new WaitForSeconds(RECONNECT_DELAY_SECONDS);

        PhotonNetwork.NickName = device.ToString();
        PhotonNetwork.ConnectUsingSettings();
    }
    #endregion

    #region Photon Callbacks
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

    public override void OnJoinedRoom()
    {
        isRefreshing = false;
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.Log($"failed to join room: error code = {returnCode}, msg = {message}");
        isRefreshing = false;
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError($"Failed to create room: error code = {returnCode}, msg = {message}");
        isRefreshing = false;
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        if (isRefreshing)
        {
            Debug.Log("Disconnected during refresh - reconnecting...");
            StartCoroutine(DelayedConnect());
        }
        else if (cause != DisconnectCause.DisconnectByClientLogic)
        {
            Debug.Log("Unexpected disconnection - attempting to reconnect...");
            PhotonNetwork.ReconnectAndRejoin();
        }
    }
    #endregion

    #region Unity Lifecycle
    private void OnApplicationPause(bool pauseStatus)
    {
        if (!pauseStatus && !PhotonNetwork.IsConnected && !isRefreshing)
            RefreshConnection();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && !PhotonNetwork.IsConnected && !isRefreshing)
            RefreshConnection();
    }
    #endregion
}
